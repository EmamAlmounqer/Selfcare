using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Security.AccessControl;
using System.Text;
using System.Web.Mvc;

namespace LP.CMS.UI.Helpers
{
    public class DaysOffset { public int y { get; set; } public int d { get; set; } public int o { get; set; } }

    public static class CommonFunctions
    {
        public static DateTime ConvertTimeZone(ControllerContext controllerContext, DateTime clientDate)
        {
            //return clientDate.ToUniversalTime();
            TimeZoneInfo serverTimezone = TimeZoneInfo.Local;
            TimeZoneInfo localTimezone = null;
            if (controllerContext.HttpContext.Request.Cookies["ClientTimeZoneName"] != null)
            {
                string daylightName = controllerContext.HttpContext.Request.Cookies["ClientTimeZoneName"].Value;
                localTimezone = TimeZoneInfo.GetSystemTimeZones().Where(x => x.DaylightName == daylightName || x.StandardName == daylightName).FirstOrDefault();
                if (localTimezone == null)//get any timezone  has client offset
                {
                    int clientDateOffset = GetClientDateOffsetInMinutes(controllerContext, clientDate);
                    localTimezone = TimeZoneInfo.GetSystemTimeZones().Where(x => x.BaseUtcOffset.TotalMinutes == clientDateOffset).FirstOrDefault();
                }
            }
            if (localTimezone == null) localTimezone = serverTimezone;
            //
            if (localTimezone.IsInvalidTime(clientDate)) clientDate = clientDate.AddHours(1);
            if (serverTimezone.DaylightName != localTimezone.DaylightName)
            {
                if (serverTimezone.IsDaylightSavingTime(DateTime.Now) && !serverTimezone.IsDaylightSavingTime(clientDate))
                    clientDate = clientDate.AddHours(1);
                if (!serverTimezone.SupportsDaylightSavingTime && localTimezone.IsDaylightSavingTime(DateTime.Now) && !localTimezone.IsDaylightSavingTime(clientDate))
                    clientDate = clientDate.AddHours(1);
            }
            return TimeZoneInfo.ConvertTime(DateTime.Parse(clientDate.ToString()), localTimezone, serverTimezone);
        }

        private static int GetClientDateOffsetInMinutes(ControllerContext controllerContext, DateTime clientDate)
        {
            int clientDateOffset = 0;
            if (controllerContext.HttpContext.Request.Cookies["DaysTimeZoneOffset"] != null)
            {
                string DaysTimeZoneOffset = controllerContext.HttpContext.Request.Cookies["DaysTimeZoneOffset"].Value;
                var daysOffsets = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DaysOffset>>(DaysTimeZoneOffset, JsonConvertHelper.ConvertSettings);

                int clientDayOfYear = clientDate.DayOfYear;
                int clientYear = clientDate.Year;
                var clientDaysOffsets = daysOffsets.FindAll(x => x.y == clientYear);
                if (clientDaysOffsets.Count == 1)
                {
                    clientDateOffset = clientDaysOffsets[0].o;
                }
                else if (clientDaysOffsets.Count == 2)
                {
                    if (clientDayOfYear >= clientDaysOffsets[0].d && clientDayOfYear < clientDaysOffsets[1].d)
                    {
                        clientDateOffset = clientDaysOffsets[0].o;
                    }
                    else
                    {
                        clientDateOffset = clientDaysOffsets[1].o;
                    }
                }
                else if (clientDaysOffsets.Count == 3)
                {
                    if (clientDayOfYear >= clientDaysOffsets[0].d && clientDayOfYear < clientDaysOffsets[1].d)
                    {
                        clientDateOffset = clientDaysOffsets[0].o;
                    }
                    else if (clientDayOfYear >= clientDaysOffsets[1].d && clientDayOfYear < clientDaysOffsets[2].d)
                    {
                        clientDateOffset = clientDaysOffsets[1].o;
                    }
                    else
                    {
                        clientDateOffset = clientDaysOffsets[2].o;
                    }
                }
                else
                {
                    clientDateOffset = System.Convert.ToInt32(TimeZoneInfo.Local.BaseUtcOffset.TotalMinutes);
                }
            }
            else
            {
                clientDateOffset = System.Convert.ToInt32(TimeZoneInfo.Local.BaseUtcOffset.TotalMinutes);
            }
            return clientDateOffset;
        }

        //for test
        //private static TimeZoneInfo createCustomTimezone()
        //{
        //    //for test to create your own TimeZoneInfo......................
        //    // Define transition times to/from DST
        //    TimeZoneInfo.TransitionTime startTransition, endTransition;
        //    startTransition = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 4, 0, 0),
        //                                                                      10, 2, DayOfWeek.Sunday);
        //    endTransition = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 3, 0, 0),
        //                                                                    3, 2, DayOfWeek.Sunday);
        //    // Define adjustment rule
        //    TimeSpan delta = new TimeSpan(1, 0, 0);
        //    TimeZoneInfo.AdjustmentRule adjustment = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(new DateTime(1999, 10, 1),
        //                                          DateTime.MaxValue.Date, delta, startTransition, endTransition);
        //    // Create array for adjustment rules
        //    TimeZoneInfo.AdjustmentRule[] adjustments = { adjustment };
        //    // Define other custom time zone arguments
        //    string displayName = "(UTC+03:00) Dhaka";
        //    string standardName = "KSA Standard Time";
        //    string daylightName = "KSA Daylight Time";
        //    TimeSpan offset = new TimeSpan(3, 0, 0);
        //    // Create custom time zone without copying DST information
        //    return TimeZoneInfo.CreateCustomTimeZone(standardName, offset, displayName, standardName, daylightName, adjustments, true);
        //}

        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            HashSet<TKey> seenKeys = new HashSet<TKey>();
            foreach (TSource element in source)
            {
                if (seenKeys.Add(keySelector(element)))
                {
                    yield return element;
                }
            }
        }

        #region Extension Function

        public static string GetFullPropertyName<T, TProperty>(Expression<Func<T, TProperty>> exp)
        {
            MemberExpression memberExp;
            if (!TryFindMemberExpression(exp.Body, out memberExp))
                return string.Empty;

            var memberNames = new Stack<string>();
            do
            {
                memberNames.Push(memberExp.Member.Name);
            }
            while (TryFindMemberExpression(memberExp.Expression, out memberExp));

            return string.Join(".", memberNames.ToArray());
        }

        // code adjusted to prevent horizontal overflow
        private static bool TryFindMemberExpression(Expression exp, out MemberExpression memberExp)
        {
            memberExp = exp as MemberExpression;
            if (memberExp != null)
            {
                // heyo! that was easy enough
                return true;
            }
            // ...which are the cases checked in IsConversion
            if (IsConversion(exp) && exp is UnaryExpression)
            {
                memberExp = ((UnaryExpression)exp).Operand as MemberExpression;
                if (memberExp != null)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsConversion(Expression exp)
        {
            return (
                exp.NodeType == ExpressionType.Convert ||
                exp.NodeType == ExpressionType.ConvertChecked
            );
        }

        #endregion Extension Function

        #region Helpers Functions

        public static string GetMaxlength<TModel>(string PropretyName)
        {
            Type type = typeof(TModel);
            StringLengthAttribute strLenAttr = type.GetProperty(PropretyName).GetCustomAttributes(typeof(StringLengthAttribute), false).Cast<StringLengthAttribute>().FirstOrDefault();
            string maxlength = "";
            if (strLenAttr != null)
            {
                maxlength = " maxlength='" + strLenAttr.MaximumLength + "' ";
            }
            return maxlength;
        }

        public static string GetMaxlength<TModel>(string PropretyName, string filterFieldName)
        {
            if (string.IsNullOrEmpty(PropretyName)) return "";
            Type type = typeof(TModel);
            if (filterFieldName != "")
            {
                PropretyName = filterFieldName.Split(',')[0] == null ? "" : filterFieldName.Split(',')[0];
            }
            StringLengthAttribute strLenAttr = type.GetProperty(PropretyName).GetCustomAttributes(typeof(StringLengthAttribute), false).Cast<StringLengthAttribute>().FirstOrDefault();
            string maxlength = "";
            if (strLenAttr != null)
            {
                maxlength = "maxlength='" + strLenAttr.MaximumLength + "' ";
            }
            return maxlength;
        }

        public static string GetClientSideValidationAttributrs<TModel>(HtmlHelper<TModel> helper, ModelMetadata metaData, string propertyName)
        {
            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(propertyName, metaData);
            if (Attributes.Count > 0)
                return Attributes.Aggregate(new StringBuilder(),

                (a, b) => a.Append(" ").Append(b.Key).Append("=").Append("'" + b.Value + "'"),
                (a) => a.Remove(0, 1).ToString());
            return "";
        }

        public static string ConvertDictinaryToHtmlAttributes(IDictionary<string, string> Attributes)
        {
            if (Attributes == null)
                return "";

            return Attributes.Aggregate(new StringBuilder(),
            (a, b) => a.Append(b.Key).Append("=").Append("'" + b.Value + "'"),
            (a) => a.ToString());
        }

        public static void setFolderPermission(string targetFolder, FileSystemRights fileSystemRights)
        {
            string sUsername = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            DirectoryInfo myDirectoryInfo = new DirectoryInfo(targetFolder);
            DirectorySecurity myDirectorySecurity = myDirectoryInfo.GetAccessControl();
            //FileSystemRights.Read | FileSystemRights.Write | FileSystemRights.Modify | FileSystemRights.CreateFiles | FileSystemRights.DeleteSubdirectoriesAndFiles
            bool successful = false;
            myDirectorySecurity.ModifyAccessRule(AccessControlModification.Add, new FileSystemAccessRule(sUsername, fileSystemRights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow), out successful);//.AddAccessRule(new FileSystemAccessRule(sUsername, fileSystemRights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
            myDirectoryInfo.SetAccessControl(myDirectorySecurity);
        }

        public static void GrantFullPermissionForEveryOneOnFile(string filePath)
        {
            var fileSystemRights = FileSystemRights.Read | FileSystemRights.Write | FileSystemRights.Modify;
            FileInfo myFileInfo = new FileInfo(filePath);
            FileSecurity myFileSecurity = myFileInfo.GetAccessControl();
            bool successful = false;
            myFileSecurity.ModifyAccessRule(AccessControlModification.Add, new FileSystemAccessRule("everyone", fileSystemRights, AccessControlType.Allow), out successful);
            myFileInfo.SetAccessControl(myFileSecurity);
        }

        public static void GrantFullPermissionForEveryOneOnDirectory(string directoryPath)
        {
            var fileSystemRights = FileSystemRights.Read | FileSystemRights.Write | FileSystemRights.Modify;
            DirectoryInfo myDirectoryInfo = new DirectoryInfo(directoryPath);
            DirectorySecurity myDirectorySecurity = myDirectoryInfo.GetAccessControl();
            bool successful = false;
            myDirectorySecurity.ModifyAccessRule(AccessControlModification.Add, new FileSystemAccessRule("everyone", fileSystemRights, AccessControlType.Allow), out successful);
            myDirectoryInfo.SetAccessControl(myDirectorySecurity);
        }

        #endregion Helpers Functions
    }
}