using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using VMSA.Common.ErrorHandling;

namespace VMSA.Common.PropertyAttribute
{
    //TODO :: AAlzu'bi : Optimze reflection code
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class Constraints : Attribute
    {
        public bool Required { set; get; }
        public int MaxLength { set; get; }
        public int MinLength { set; get; }
        public int Length { set; get; }
        public string Type = "int";
        public string FillString = " ";
        public string FieldSparation = "|";
        public bool ToBePuplish = true;
        public string DateFormat;
      //  public Constraints() { Length = 1000; }


    }
    public static class ConstraintManager
    {
        public static void CheckConstraints<T>(T obj, bool isLengthAConstraint = true)
        {
            PropertyInfo[] properties = obj.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {

                if (property.PropertyType.IsEnum)
                    continue;

                object value = property.GetValue(obj, null);
                // Get custom attributes of type Constraint
                object[] attributesList = property.GetCustomAttributes(typeof(Constraints), false);
                if (attributesList.Length == 0)
                    continue;

                // Multiple attributes is not allowed, first attribute is considered
                Constraints attributes = (Constraints)attributesList[0];

                if (attributes != null)
                {
                    // Check Required Constraint
                    if (attributes.Required)
                    {


                        if (value == null)
                        {
                            throw new ConstraintViolationException(String.Concat(property.Name, " property required"));
                        }
                        if (attributes.Type == "string" && string.IsNullOrWhiteSpace(value.ToString()))
                        {
                            throw new ConstraintViolationException(String.Concat(property.Name, " property required"));
                        }
                        else if ((value is int && ((int)value) == 0) || (value is float && ((float)value) == 0))
                        {
                            throw new ConstraintViolationException(String.Concat(property.Name, " property required"));
                        }
                    }

                    if (isLengthAConstraint)
                    {
                        if (value != null && (attributes.Length != 0 || attributes.MaxLength != 0 || attributes.MinLength != 0))
                        {
                            int length = (value.ToString()).Length;
                            // Check length
                            if (attributes.Length != 0 && attributes.Length != length)
                            {
                                throw new ConstraintViolationException(String.Concat(property.Name, " length must be ", attributes.Length.ToString()));

                            }
                            else
                            {
                                if (attributes.MinLength != 0 && attributes.MinLength > length)
                                {
                                    throw new ConstraintViolationException(String.Concat(property.Name, " length should not be less than ", attributes.MinLength.ToString()));
                                }
                                if (attributes.MaxLength != 0 && attributes.MaxLength < length)
                                {
                                    throw new ConstraintViolationException(String.Concat(property.Name, " length should not be more than ", attributes.MaxLength.ToString()));
                                }
                            }
                        }
                    }
                    else
                    {
                        if ((value ?? "").ToString().Length > attributes.Length && attributes.Type != "Date")
                            throw new ConstraintViolationException(string.Format("{0} : length Must be equal {1}, FieldValue={2}", property.Name, attributes.Length, obj));
                        else
                        {
                            if (attributes.Type == "int" && !(value ?? "").ToString().IsNumeric())
                            {
                                throw new ConstraintViolationException(string.Format("{0} : Can't Conatains symbols or alphabets it must be a number, FieldValue={1}", property.Name, obj));
                            }

                            if (attributes.Type == "Email")
                            {
                                try
                                {
                                    if (!Regex.IsMatch(value.ToString(),
                                          @"^(?("")(""[^""]+?""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                                          @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9]{2,17}))$",
                                          RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(2000)))
                                    {
                                        throw new ConstraintViolationException(string.Format("{0} : Missing Email Address, FieldValue={1}", property.Name, obj));
                                    }
                                }
                                catch (RegexMatchTimeoutException)
                                {
                                    throw new ConstraintViolationException(string.Format("{0} : Missing Email Address, FieldValue={1}", property.Name, obj));
                                }
                            }
                            if (attributes.Type == "Date")
                            {
                                DateTime dt = DateTime.Now;
                                if (!DateTime.TryParseExact(value.ToString(), attributes.DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                    throw new ConstraintViolationException(string.Format("{0} : Missing Date Format, FieldValue={1}", property.Name, obj));
                            }

                        }
                    }
                }
            }



        }
        public static Boolean IsNumeric(this Object Expr)
        {
            try
            {
                if (Expr is string)
                    double.Parse(Expr as string);
                else
                    double.Parse(Expr.ToString());
                return true;
            }
            catch { }
            return false;
        }

    }
}
