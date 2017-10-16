/**********************************************************************************/
/*Class Name    :  Redemption.cs                                                  */
/*Created By    :  Osama alkhalaf [abu zaid]                                      */
/*Creation Date  :  22/06/2014                                                    */
/*Comment       : to management member get member                                 */
/**********************************************************************************/
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.InteropServices;
using LP.Core.Utilities.Logging;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.BusinessLogic.Modules.NumberBooking;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;

namespace LP.WSC.BusinessLogic.Modules
{
    public class RedemptionAddServiceResult
    {
        public int IsServiceAddedInviter { get; set; }
        public int IsServiceAddedInvitee { get; set; }
        public bool IsInviterHaveAllServices { get; set; }
        public string MSISDNInviter { get; set; }
    }
    public class Redemption : IDisposable
    {
        private string Enable_Redemption = ConfigurationManager.AppSettings["Enable_Redemption"] ?? "false";
        private string Send_SMS_MGM = ConfigurationManager.AppSettings["Send_SMS_MGM"] ?? "false";
        #region ------------ Constructor ------------
        public Redemption()
        {
            this.nResultCode = -99;
            this.bResultCode = false;
            this.PromotionCode = string.Empty;
            this.Msisdn = string.Empty;
        }
        #endregion

        #region ------------ Member ------------

        public string PromotionCode { get; set; }

        public string Msisdn { get; set; }

        public int InviteeRegid { get; set; }

        public int? ServiceId { get; set; }

        public int InviterRegid { get; set; }

        public int Regid { get; set; }

        public int nResultCode { get; set; }

        public bool bResultCode { get; set; }

        #endregion

        #region ------------ Method :  GetPromotionCode ------------
        //the following method need one parameter >>>Regid
        //code and expiry date
        public string GetPromotionCode()
        {
            //using (var db = new WSCEntities())
            //{
            //    var registration = db.Registration.FirstOrDefault(x => x.ID == this.Regid && x.IsActive);
            //    if (registration != null)
            //    {
            //        if (registration.PromoCode != null)
            //        {
            //            if (registration.PromoCodeExpiryDate > DateTime.Now)
            //            {
            //                this.PromotionCode = registration.PromoCode;
            //                this.ServiceId = registration.RedeemTypeId;
            //                this.nResultCode = 0; //success
            //            }
            //            else this.nResultCode = 1; //expired
            //        }
            //        else this.nResultCode = 3; //did not have promo code
            //    }
            //    else this.nResultCode = 2; //wrong code
            //}
            return "";
        }
        #endregion

        #region ------------ Method : RedeemPromoCode ------------
        //the following method need two parameter inviterCode
        //rename it redeem promo code
        //add new services
        //please add service name to web config >> promotionServices
        //message that you redeemed successfully
        public void RedeemPromoCode()
        {
            //using (var db = new WSCEntities())
            //{
            //    var registrationInviter = db.Registration.FirstOrDefault(x => x.IsActive);
            //    if (registrationInviter != null)
            //    {
            //        if (true) this.nResultCode = 8; //Expiry code
            //        else
            //        {
            //            var registrationInvitee = db.Registration.FirstOrDefault(x => x.ID == this.InviteeRegid && x.IsActive);
            //            if (registrationInvitee != null)
            //            {
            //                this.InviterRegid = registrationInviter.ID;
            //                this.ServiceId = registrationInviter.RedeemTypeId;
            //                if (registrationInviter.IDNumber == registrationInvitee.IDNumber)
            //                    this.nResultCode = 4; //inviter the same invitee
            //                else if (db.RedemptionLog.Any(x => x.InviteeRegId == this.InviteeRegid))
            //                    this.nResultCode = 2; //have other code
            //                else
            //                {
            //                    var inviter = db.RedemptionLog.FirstOrDefault(x => x.InviteeRegId == this.InviterRegid);
            //                    if (inviter != null && inviter.InviterRegId == this.InviteeRegid)
            //                        this.nResultCode = 3; //inviter & invitee change code
            //                }
            //                if (this.nResultCode != -99) return;

            //                #region --------- Add Service ---------------


            //                if (bool.Parse(Enable_Redemption))
            //                {
            //                    RedemptionAddServiceResult redemptionAddServiceResult = AddSrvices(registrationInviter.PrimaryMSISDN);

            //                    #region --Casting object --
            //                    if (redemptionAddServiceResult == null)
            //                    {
            //                        redemptionAddServiceResult =
            //                             new RedemptionAddServiceResult
            //                             {
            //                                 IsServiceAddedInvitee = 0,
            //                                 IsServiceAddedInviter = 0,
            //                                 IsInviterHaveAllServices = true,
            //                                 MSISDNInviter = registrationInviter.PrimaryMSISDN
            //                             };
            //                    }

            //                    #endregion

            //                    #region --Add Redmption log  --
            //                    var newRedemption = new RedemptionLog()
            //                    {
            //                        InviteeRegId = this.InviteeRegid,
            //                        InviterRegId = this.InviterRegid,
            //                        CreationDate = DateTime.Now,
            //                        InviterCode = this.PromotionCode,
            //                        InviteeRewaredStatus = redemptionAddServiceResult.IsServiceAddedInvitee,
            //                        InviterRewaredStatus = redemptionAddServiceResult.IsServiceAddedInviter
            //                    };
            //                    db.RedemptionLog.Add(newRedemption);
            //                    db.SaveChanges();
            //                    #endregion

            //                    #region -- Send Sms If Inviter have all serivecs  --
            //                    if (redemptionAddServiceResult.IsInviterHaveAllServices)
            //                    {
            //                        string addMgmServiceFailure = GeneralMethod.GetValue("AddMGMServiceFailure");
            //                        if (bool.Parse(Send_SMS_MGM))
            //                            CommonAPIs.SendSMS("Virgin", redemptionAddServiceResult.MSISDNInviter, addMgmServiceFailure, false);
            //                    }
            //                    #endregion
            //                }
            //                this.nResultCode = 0;
            //                #endregion
            //            }
            //            else this.nResultCode = 9; //invalid invitee code
            //        }//expiry code
            //    }
            //    else this.nResultCode = 1; //wrong code
            //}
        }

        private RedemptionAddServiceResult AddSrvices(string msisdnInviterin)
        {
            string msisdnInvitee;
            string msisdnInviter;
            int isServiceAddedInviter = 0;
            bool isInviterHaveAllServices = true;
            int isServiceAddedInvitee = 0;
            RedemptionAddServiceResult o = null;
            GeneralMethod.IsMsisdnValidToAddCountryCode(this.Msisdn, out msisdnInvitee, "RedeemPromoCode");
            GeneralMethod.IsMsisdnValidToAddCountryCode(msisdnInviterin, out msisdnInviter, "RedeemPromoCode");
            string inviteepromotionServices = GeneralMethod.GetValue("InviteepromotionServices");
            string[] listOfinviterpromotionCountersName = GeneralMethod.GetValue("listOfinviterpromotionCountersName").Split(';');
            string[] listOfinviterpromotionServicesName = GeneralMethod.GetValue("listOfinviterpromotionServicesName").Split(';');
            try
            {
                if (NobillCustomerDetails.AddCustomerService(msisdnInvitee, inviteepromotionServices.Trim()) == 0)
                    isServiceAddedInvitee = 1;
                else
                {
                    SendEmail(msisdnInvitee, inviteepromotionServices, "Add Service error MGM", "osamaj@leading-point.com");
                }
            }
            catch
            {
                SendEmail(msisdnInvitee, inviteepromotionServices, "Add Service error MGM", "osamaj@leading-point.com");
            }

            var listOfCounter = CommonAPIs.GetAccountCounters(msisdnInviter);
            int ii = listOfinviterpromotionCountersName.Length;
            for (int i = 0; i < ii; i++)
            {
                if (listOfCounter.Any(x => x.ID == listOfinviterpromotionCountersName[i].Trim())) continue;
                isInviterHaveAllServices = false;
                try
                {
                    if (NobillCustomerDetails.AddCustomerService(msisdnInviter, listOfinviterpromotionServicesName[i].Trim()) == 0) isServiceAddedInviter = 1;
                    else SendEmail(msisdnInviter, listOfinviterpromotionServicesName[i].Trim(), "Add Service error MGM", "osamaj@leading-point.com");
                    break;
                }
                catch
                {
                    SendEmail(msisdnInviter, listOfinviterpromotionServicesName[i].Trim(), "Add Service error MGM", "osamaj@leading-point.com");
                }
            }

            o =
                new RedemptionAddServiceResult
                {
                    IsServiceAddedInviter = isServiceAddedInviter,
                    IsServiceAddedInvitee = isServiceAddedInvitee,
                    IsInviterHaveAllServices = isInviterHaveAllServices,
                    MSISDNInviter = msisdnInviter,
                };
            return o;

        }

        private void RemoveSrvices()
        {
            string msisdnInvitee;
           
          
          
            GeneralMethod.IsMsisdnValidToAddCountryCode(this.Msisdn, out msisdnInvitee, "RedeemPromoCode");
           // GeneralMethod.IsMsisdnValidToAddCountryCode(this.msisdnInviterin, out msisdnInviter, "RedeemPromoCode");
            string inviteepromotionServices = GeneralMethod.GetValue("InviteepromotionServices");
            string[] listOfinviterpromotionCountersName = GeneralMethod.GetValue("listOfinviterpromotionCountersName").Split(';');
            string[] listOfinviterpromotionServicesName = GeneralMethod.GetValue("listOfinviterpromotionServicesName").Split(';');
            string InviteepromotionCountersName = GeneralMethod.GetValue("InviteepromotionCountersName");
            var listOfCounter = CommonAPIs.GetAccountCounters(msisdnInvitee);
            try
            {
                if (listOfCounter.Any(x => x.ID == InviteepromotionCountersName.Trim()))
                {
                    if (NobillCustomerDetails.RemoveCustomerService(msisdnInvitee, inviteepromotionServices.Trim()) == 0)
                    { }
                    else
                    {
                        SendEmail(msisdnInvitee, inviteepromotionServices, "Remove Service error MGM", "osamaj@leading-point.com");
                    }
                }
            }
            catch
            {
                SendEmail(msisdnInvitee, inviteepromotionServices, "Remove Service error MGM", "osamaj@leading-point.com");
            }
        
            
            int ii = listOfinviterpromotionCountersName.Length;
            for (int i = 0; i < ii; i++)
            {
                if (listOfCounter.Any(x => x.ID == listOfinviterpromotionCountersName[i].Trim()))
                {

                    try
                    {
                        if (NobillCustomerDetails.RemoveCustomerService(msisdnInvitee, listOfinviterpromotionServicesName[i].Trim()) == 0) { }
                        else SendEmail(msisdnInvitee, listOfinviterpromotionServicesName[i].Trim(), "Remove Service error MGM", "osamaj@leading-point.com");
                        // break;
                    }
                    catch
                    {
                        SendEmail(msisdnInvitee, listOfinviterpromotionServicesName[i].Trim(), "Remove Service error MGM", "osamaj@leading-point.com");
                    }
                }
            }

         
           

        }

        private bool SendEmail(string msisdn, string inviteepromotionServices, string emailobject, string email)
        {
            var securityManagement = new SecurityManagement.SecurityManagement();
            string mailBody = msisdn + " " + inviteepromotionServices.Trim();
            securityManagement.sendEmail(mailBody, emailobject, email);
            return true;
        }


        #endregion

        #region ------------ Method : GetInviterData ------------

        //the following method need one parameter >>>msisdn
        //to get inviter data by msisdn of invitee 
        //msisdn, code, expiry date
        public
        InviterDataResult GetInviterData()
        {
            var inviterData = new InviterDataResult();
            using (var gm = new GeneralMethod())
            using (var db = new WSCEntities())
            {
                int regId = gm.GetRegIdByMsisdn(this.Msisdn);
                var redemptionLog = db.RedemptionLog.FirstOrDefault(x => x.InviteeRegId == regId);
                //TODO:CHECK redemptionLog
                if (redemptionLog != null)
                {
                    var regData = db.Registration.FirstOrDefault(x => x.ID == redemptionLog.InviterRegId);

                    if (regData != null)
                    {
                        inviterData = new InviterDataResult { PromotionCode = redemptionLog.InviterCode, MSISDN = regData.PrimaryMSISDN };
                        this.nResultCode = 0;
                    }
                }
                else
                {
                    this.nResultCode = 1;
                }
            }
            return inviterData;
        }
        #endregion

        #region ------------ Method : GetAllInviteesMSISDN ------------
        //return list of MSISDN for invitee by inviter code or MSISDN
        //take two optional parameter msisdn and promo code 

        public InviteeDataResult GetAllInviteesMSISDN()
        {
            var result = new InviteeDataResult();
            using (var gm = new GeneralMethod())
            using (var db = new WSCEntities())
            {
                var registration = db.Registration.FirstOrDefault(x => x.ID == this.InviterRegid && x.IsActive);
                if (registration == null) return result;

                var listOfRedmptionLog =
                    db.RedemptionLog.Where(
                        x => x.InviterRegId == this.InviterRegid).Select(x => x.InviteeRegId).ToList();
                //   result.InviteeMsisdnList.AddRange(listOfRedmptionLog.Select(item => gm.GetMsisdnByRegisterId(item,db)));

                foreach (var item in listOfRedmptionLog)
                {
                    string msis = gm.GetMsisdnByRegisterId(item, db);
                    if (!string.IsNullOrEmpty(msis))
                    {
                        result.InviteeMsisdnList.Add(msis);
                    }
                }
                result.NumberOfInvitee = result.InviteeMsisdnList.Count;
                this.nResultCode = 0;
            }
            return result;
        }


        public int ResetPromoCodeRdemption()
        {
            RemoveSrvices();
            int resultCode = 0;
            try
            {
                using (var db = new WSCEntities())
                {
                    var redemptionLogList = db.RedemptionLog.Where(x => x.InviteeRegId == this.InviteeRegid || x.InviterRegId==this.InviterRegid);
                    db.RedemptionLog.RemoveRange(redemptionLogList);
                    db.SaveChanges();
                    resultCode = 0;
                }
            }
              
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                resultCode = -1;
            }
            return resultCode;
        }
        #endregion





        #region ------------ Method : GetRedemptionByCode ------------
        //the following method need one parameter >>>promoCode
        public RedemptionLog GetRedemptionByCode()
        {
            using (var db = new WSCEntities())
            {
                return db.RedemptionLog.FirstOrDefault(x => x.InviterCode.Equals(this.PromotionCode, StringComparison.OrdinalIgnoreCase));
            }
        }
        #endregion

        #region ------------ Method :  GeneratePromoCode ------------
        //the following method need one parameter >>>msisdn
        public string GeneratePromoCode(string msisdn)
        {
            return BookingCodeGenerator.GetBookingCode(msisdn.Substring(msisdn.Length - 7, 7)).Substring(0, 6);
        }
        #endregion

        #region ------------ Method :  GeneratePromoExistingAccount ------------
        public bool GeneratePromoExistingAccount()
        {
            //using (var db = new WSCEntities())
            //{
            //    var listOfRegistration = db.Registration.Where(x => x.PromoCode == null && x.IsActive).ToList();
            //    foreach (var item in listOfRegistration)
            //    {
            //        this.Msisdn = item.PrimaryMSISDN;
            //        item.PromoCode = GeneratePromoCode(this.Msisdn);
            //        item.PromoCodeExpiryDate = DateTime.Now.AddMonths(3);//needed to update
            //        item.RedeemTypeId = 1;//needed to update
            //        db.SaveChanges();
            //        this.bResultCode = true;
            //    }
            //}
            //return this.bResultCode;
            return true;
        }
        #endregion









        #region------------ Private Methods ------------

        #region ------------ Method: Dispose ------------
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
        #endregion

        #endregion



    }

    public class GeneralMethod : IDisposable
    {
        #region Method :: GetRegIdByMsisdn
        public int GetRegIdByMsisdn(string msisdn, [Optional] WSCEntities db)
        {
            if (db == null) db = new WSCEntities();
            int regId;
            var register = db.Registration.FirstOrDefault(x => x.PrimaryMSISDN == msisdn && x.IsActive);
            if (register != null && register.PrimaryMSISDN != null)
            {
                regId = register.ID;
            }
            else
            {
                string msg = string.Format("there is no Registration record for msisdn equal <<<<{0} >>>>", msisdn);
                LPLogger.Error(msg);
                throw new Exception(msg);
            }
            return regId;
        }
        #endregion

        #region Method :: GetMsisdnByRegisterId
        public string GetMsisdnByRegisterId(int? id, [Optional] WSCEntities db)
        {
            if (db == null) db = new WSCEntities();
            string msisdn;
            var register = db.Registration.FirstOrDefault(x => x.ID == id && x.IsActive);
            if (register != null && register.PrimaryMSISDN != null)
            {
                msisdn = register.PrimaryMSISDN;
            }
            else
            {
                string msg = string.Format("there is no Registration record for id equal <<<<{0} >>>>", id);
                LPLogger.Error(msg);
                throw new Exception(msg);

            }
            return msisdn;
        }
        #endregion

        #region Method :: IsMsisdnValidToAddCountryCode
        public static bool IsMsisdnValidToAddCountryCode(string msisdn, out string MSISDN, [Optional] string methodNameOrErrorMessageToWriteInLogger)
        {
            msisdn = msisdn.Trim();
            bool result = false;
            MSISDN = msisdn;
            string countryCode = GetValue("COUNTRY_CODE");
            if (msisdn.StartsWith("+"))
            {
                msisdn = msisdn.Remove(0, 1);
            }
            if (msisdn.Length == 12 && msisdn.StartsWith(countryCode))
            {
                MSISDN = msisdn;
                result = true;
            }
            else if (!string.IsNullOrEmpty(msisdn) && msisdn.Length >= 9)
            {
                if (msisdn.Length == 9)
                {
                    MSISDN = countryCode + msisdn;
                    result = true;
                }
                else if (msisdn.StartsWith("0"))
                {
                    if (msisdn.Length == 10)
                    {
                        msisdn = msisdn.Remove(0, 1);
                    }
                    if (msisdn.Length > 12)
                    {
                        int numberofchartodelete = msisdn.Length - 12;
                        msisdn = msisdn.Remove(0, numberofchartodelete);
                    }
                    if (msisdn.Length == 12 && msisdn.StartsWith(countryCode))
                    {
                        MSISDN = msisdn;
                        result = true;
                    }
                    else if (msisdn.Length == 9)
                    {
                        MSISDN = countryCode + msisdn;
                        result = true;

                    }
                    else
                    {
                        if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                        LPLogger.Error(string.Format("1.MSISDN is null or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
                    }
                }
                else
                {
                    if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                    LPLogger.Error(string.Format("2.MSISDN is null or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
                }

            }
            else
            {
                MSISDN = msisdn;
                if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                LPLogger.Error(string.Format("3.MSISDN is null  or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
            }
            return result;
        }
        #endregion

        #region Method :: IsMsisdnValidToAddCountryCode
        public static bool IsMsisdnValidToRemoveCountryCode(string msisdn, out string MSISDN, [Optional] string methodNameOrErrorMessageToWriteInLogger)
        {
            bool result = false;
            msisdn = msisdn.Trim();
            MSISDN = msisdn;
            string countryCode = GetValue("COUNTRY_CODE");
            if (msisdn.Length == 12 && msisdn.StartsWith(countryCode))
            {
                MSISDN = msisdn.Remove(0, 3);
                result = true;
            }
            else if (!string.IsNullOrEmpty(msisdn) && msisdn.Length > 9)
            {
                if (msisdn.StartsWith("+"))
                {
                    msisdn = msisdn.Remove(0, 1);
                }
                if (msisdn.Length == 10 && msisdn.StartsWith("0"))
                {
                    msisdn = msisdn.Remove(0, 1);
                }
                if (msisdn.Length > 12 && msisdn.StartsWith("0"))
                {
                    int numberofchartodelete = msisdn.Length - 12;
                    msisdn = msisdn.Remove(0, numberofchartodelete);
                }
                if (msisdn.Length == 12 && msisdn.StartsWith(countryCode))
                {
                    MSISDN = msisdn.Remove(0, 3);
                    result = true;
                }
                else
                {
                    if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                    LPLogger.Error(string.Format("3.MSISDN is null  or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
                }

            }
            else if (msisdn.Length == 9) result = true;
            else
            {
                if (methodNameOrErrorMessageToWriteInLogger == null) methodNameOrErrorMessageToWriteInLogger = string.Empty;
                LPLogger.Error(string.Format("3.MSISDN is null  or invalid the msisdn {2}, when we call method <<<{0}>>> @ {1} the msisdn length is<<<{3}>>>", methodNameOrErrorMessageToWriteInLogger, DateTime.Now, msisdn, msisdn.Length));
            }
            return result;
        }
        #endregion

        #region Method :: Cast
        public static abuzaid Cast<abuzaid>(object o, abuzaid a)
        {
            return (abuzaid)o;
        }
        #endregion

        #region ------------ Method: Dispose ------------
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
        #endregion

        #region  ------------ Method :: GetValue  ------------
        public static string GetValue(string key)
        {
            var value = ConfigurationManager.AppSettings.Get(key);
            if (value != null) return value;
            value = string.Empty;
            LPLogger.Error(string.Format("cant find key in web config with key name is : <<{0}>>", key));
            return value;
        }
        #endregion

    }
}
