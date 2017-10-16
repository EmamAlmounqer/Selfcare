using System.Xml;


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;




namespace LP.WSC.BusinessLogic.Utilities
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class WSCEnumAttribute : Attribute
    {
        public WSCEnumAttribute(string value)
        {
            this.Value = value;
        }

        public string Value { get; private set; }
    }


    public struct Described<T> where T : struct
    {
        private T _value;
        public Described(T value) { _value = value; }
        /// <summary>
        ///  Get the Description attribute of an item.
        /// </summary>
        /// <returns>The string from the Description attribute.</returns>
        public override string ToString()
        {
            try
            {
                string text = _value.ToString();
                object[] attr = typeof(T).GetField(text).GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attr.Length == 1)
                {
                    text = ((DescriptionAttribute)attr[0]).Description;
                }
                return text;
            }
            catch
            {
                return "";
            }
        }
        public static implicit operator Described<T>(T value)
        {
            return new Described<T>(value);
        }
        public static implicit operator T(Described<T> value)
        {
            return value._value;
        }
    }




}
