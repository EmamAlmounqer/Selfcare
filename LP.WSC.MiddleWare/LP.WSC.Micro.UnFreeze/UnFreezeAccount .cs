using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.UnFreeze;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.UnFreeze
{
    public class UnFreezeAccount
    {

        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        /// <summary>
        /// Un Freeze My Account in IN
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="Email"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public bool UnFreezeMyAccount(string MSISDN, int regId, string Email, out int result)
        {
            using (WSCEntities db = new WSCEntities())
            {
                result = -99;
                if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = COUNTRY_CODE + MSISDN;
                Booked_Numbers booked_numbers = new Booked_Numbers();
                booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (booked_numbers != null)
                {
                    List<string> strList = WhiteListNumber.Split(',').ToList();
                    if (strList != null)
                    {
                        string items = strList.Find(item => item == MSISDN);
                        if (items == null)
                        {
                            if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                            {
                                MSISDN = TestPhoneNumber;
                            }
                            else
                            {
                                MSISDN = booked_numbers.BookedNumber;
                            }
                        }
                    }

                    result = NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.status, SubscibtionPropertyValue.activeInUse);
                    if (result == 0)
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    //number not found.
                    result = -1;
                    return false;
                }
            }
        }
    }
}