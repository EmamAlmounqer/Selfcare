using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Xml;
using System.Xml.Linq;
using System.Collections;
using System.Reflection;

namespace LP.Utilities
{
    public class GeneralFunctions
    {
        public static bool tryParseValueDate(string valueDate, ref DateTime dtValueDate)
        {
            bool isParsed = false;
            if (valueDate.Length == 8 && DateTime.TryParseExact(valueDate, "yyyyMMdd",
                                        System.Globalization.CultureInfo.InvariantCulture,
                                         System.Globalization.DateTimeStyles.None,
                                         out dtValueDate))
            {
                if (int.Parse(dtValueDate.ToString("yyyyMMdd")) > 19000101)
                    isParsed = true;
            }
            else if (valueDate.Length == 6 &&
                DateTime.TryParseExact(valueDate, "yyMMdd",
                                        System.Globalization.CultureInfo.InvariantCulture,
                                         System.Globalization.DateTimeStyles.None,
                                         out dtValueDate)
                )
            {
                isParsed = true;
            }
            return isParsed;
        }
        public static DataTable ConvertIEnumerableToDataTable(IEnumerable dataSource)
        {
            System.Reflection.PropertyInfo[] propInfo = null;
            DataTable dt = new DataTable();
            //DateTime objDT = DateTime.Now;

            foreach (object o in dataSource)
            {
                propInfo = o.GetType().GetProperties();

                for (int i = 0; i < propInfo.Length; i++)
                {
                    dt.Columns.Add(propInfo[i].Name);

                    //if (propInfo[i].Name.Contains("Date"))
                    //    dt.Columns[i].DataType = typeof(DateTime);
                }
                break;
            }

            foreach (object tempObject in dataSource)
            {
                DataRow dr = dt.NewRow();

                for (int i = 0; i < propInfo.Length; i++)
                {
                    object t = tempObject.GetType().InvokeMember(propInfo[i].Name, BindingFlags.GetProperty, null, tempObject, new object[] { });
                    if (t != null)
                    {
                        //if (t.GetType().Equals(typeof(DateTime)))
                        //    dr[i] = Convert.ToDateTime(t);
                        //else
                        dr[i] = t.ToString();
                    }
                }
                dt.Rows.Add(dr);
            }
            return dt;
        }
    }
}
