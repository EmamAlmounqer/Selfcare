using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.NotificationIntegration;
using LP.WSC.Micro.DataContract.CustomerPreferences;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;

namespace LP.WSC.Micro.CustomerPreferences.API
{
    public class CustomerPreferences
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        /// <summary>
        /// Update Customer Preferences 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="preferences"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool UpdateCustomerPreferences(string MSISDN, int regId, List<preferences> preferences, out int responseCode)
        {
            SubscibtionPropertyValue subscibtionpropertyvalue;
            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN.StartsWith("0"))
                {
                    MSISDN = MSISDN.Remove(0, 1);
                }
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber != null)
                {
                    foreach (var item in preferences)
                    {
                        var preference = db.Preference.FirstOrDefault(x => x.ID == item.PreferenceID);
                        if (preference != null)
                        {
                            bool value = preference.AcceptableValues.Split(',').Any(x => x.ToLower().Equals(item.Value.ToLower()));
                            if (!value)
                            {
                                responseCode = -2;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = -2;
                            return false;
                        }
                    }
                    foreach (var preference in preferences)
                    {
                        switch (preference.PreferenceID)
                        {
                            case (int)DataContract.CustomerPreferences.Preference.PostCallNotification:
                                subscibtionpropertyvalue = Convert.ToBoolean(preference.Value) == true ? SubscibtionPropertyValue.yes : SubscibtionPropertyValue.no;
                                NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.sendpostcallbalance, subscibtionpropertyvalue);
                                break;
                        }
                    }
                }
                else
                {
                    responseCode = -1;
                    return false;
                }
            }
            responseCode = 0;
            return true;
        }
        /// <summary>
        /// Get Customer Preferences
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public List<preferences> GetCustomerPreferences(string MSISDN, int regId, out int responseCode)
        {
            List<preferences> preferences = new List<DataContract.CustomerPreferences.preferences>();
            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN.StartsWith("0"))
                {
                    MSISDN = MSISDN.Remove(0, 1);
                }
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber != null)
                {
                    var preferencevalues = db.Preference.ToList();
                    foreach (var preference in preferencevalues)
                    {
                        switch (preference.ID)
                        {
                            case (int)DataContract.CustomerPreferences.Preference.PostCallNotification:
                                preferences.Add(new DataContract.CustomerPreferences.preferences { PreferenceID = (int)DataContract.CustomerPreferences.Preference.PostCallNotification, Value = GetSubscribtionData(MSISDN).ToString() });
                                break;
                        }
                    }
                }
                else
                {
                    responseCode = -1;
                    return preferences;
                }
            }
            responseCode = 0;
            return preferences;
        }
        /// <summary>
        /// Get Subscribtion Data(number status and settings)
        /// </summary>
        /// <param name="MSISDN">971585003220</param>
        /// <returns></returns>
        public bool GetSubscribtionData(string MSISDN)
        {
            NobillCommunicator.VMNobillAPIs.SubscribtionData subscribtionData;
            subscribtionData = null;
            int responseResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionData);
            if (Convert.ToBoolean(subscribtionData.send_post_call_balance))
                return true;
            else
                return false;
        }
    }
}