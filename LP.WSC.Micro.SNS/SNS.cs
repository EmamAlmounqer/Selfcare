using LP.WSC.Core.NotificationContract;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace LP.WSC.Micro.SNS
{
    public class SNS
    {
        private int eventID = Convert.ToInt16(ConfigurationManager.AppSettings["eventID"].ToString());
        /// <summary>
        /// Save Customer Selection (SNS APIs)
        /// </summary>
        /// <param name="email"></param>
        /// <param name="number"></param>
        /// <param name="planIds"></param>
        /// <param name="customerName"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public bool SaveCustomerSelection(string email, string number, string planIds, string customerName, out int result)
        {
            Core.Utilites.PostEventData postEventData = new Core.Utilites.PostEventData();
            if (string.IsNullOrEmpty(planIds) || planIds.StartsWith(",") || !(Regex.Match(planIds.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(planIds.Trim(), @"([0-9]){1}$").Success))
            {
                result = -1;
                return false;
            }
            if (string.IsNullOrEmpty(planIds) || string.IsNullOrEmpty(number) || string.IsNullOrEmpty(email))
            {
                result = -2;
                return false;
            }
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    SaveCustomerSelection SaveCustomerSelectionObj = new SaveCustomerSelection()
                    {
                        CreationDate = DateTime.Now,
                        Email = email,
                        PlanIDs = planIds,
                        SelectedNumber = number,
                        CustomerName = customerName
                    };
                    db.SaveCustomerSelection.Add(SaveCustomerSelectionObj);
                    db.SaveChanges();
                    CommonUtilites CommonUtilitesobj = new CommonUtilites();
                    bool SendNotification = CommonUtilitesobj.SendDirectNotification(eventID, email, postEventData);
                    result = 0;
                    return true;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    result = -3;
                    return false;
                }
            }

        }
    }
}