using LP.WSC.DataAccess;
using System;
using System.Linq;
using LP.WSC.Core.Utilites;
using System.Configuration;
using LP.WSC.Core.MNPValidation;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.VerifyMNPNumbers
{
    public class VerifyMNPNumbers
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string MNP_Flag = ConfigurationManager.AppSettings.Get("MNP_Flag");
        public bool checkVerifyMNP(string externalNumber, int @operator, out int responseCode)
        {
            MNPValidation mnpvalidation = new MNPValidation();

            int? RegId=null;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = int.Parse(ClientContext.Instance["RegId"]);
            }

            using (WSCEntities db = new WSCEntities())
            {
                if (externalNumber.StartsWith("+"))
                {
                    externalNumber = externalNumber.Remove(0, 1);
                }
                if (externalNumber.StartsWith("0"))
                {
                    externalNumber = externalNumber.Remove(0, 1);
                }
                if (!externalNumber.StartsWith(COUNTRY_CODE))
                {
                    externalNumber = COUNTRY_CODE + externalNumber;
                }
                int result = mnpvalidation._MNPValidation(externalNumber, @operator);
                if (result == 0 || Convert.ToBoolean(MNP_Flag))
                {
                    Booked_Numbers ExternalNumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.BookedNumber == externalNumber);
                    if (ExternalNumber != null)
                    {
                        if (ExternalNumber.ReservationStatus == (int)ReservationType.MNPInitial && ExternalNumber.RegId == RegId)
                        {
                                responseCode = 0;
                                return true;
                        }

                        if ((ExternalNumber.ReservationStatus == (int)ReservationType.commit || ExternalNumber.ReservationStatus == (int)ReservationType.initial || ExternalNumber.ReservationStatus == (int)ReservationType.MNPInitial || ExternalNumber.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                        {
                            responseCode = -1;
                            return false;
                        }
                        else
                        {
                            responseCode = 0;
                            return true;
                        }
                    }
                    else
                    {
                        responseCode = 0;
                        return true;
                    }
                }
                else
                {
                    responseCode = result;
                    return false;
                }
            }
        }
    }
}