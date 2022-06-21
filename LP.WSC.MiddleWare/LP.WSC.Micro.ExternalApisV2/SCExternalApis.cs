using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContact.ExternalApis;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.ExternalApisV2
{
    public class SCExternalApis : ISCSupportService
    {
        public booleanResult EditPromoCode(PromoCodeEditModel promoCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "promoCode", promoCode } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.EditPromoCode(promoCode);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "SearchPromoCodes");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public GetPromoCodeResponse GetPromoCodeByID(int id)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "id", id } };
            GetPromoCodeResponse returnParam = new GetPromoCodeResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetPromoCodeByID(id);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "SearchPromoCodes");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public SearchPromoCodesResponse SearchPromoCodes(List<Tuple<int?, string>> plugins, int? numberOfUses, DateTime? fromExpiryDate, DateTime? toExpiryDate, string code = "", int pageSize = 0, int pageIndex = 0, string sortBy = "", bool getActualNumberOfUses = true)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "plugins", plugins }, { "numberOfUses", numberOfUses }, { "code", code }, { "pageSize", pageSize }, { "pageIndex", pageIndex }, { "toExpiryDate", toExpiryDate }, { "fromExpiryDate", fromExpiryDate }, { "getActualNumberOfUses", getActualNumberOfUses } };
            SearchPromoCodesResponse returnParam = new SearchPromoCodesResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.SearchPromoCodes(plugins, numberOfUses, code, pageSize, pageIndex, sortBy, fromExpiryDate, toExpiryDate, getActualNumberOfUses);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "SearchPromoCodes");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public SavePromoCodesResponse SavePromoCodes(List<PromoCodeEditModel> promoCodesList)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "promoCodesList", promoCodesList } };
            SavePromoCodesResponse returnParam = new SavePromoCodesResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.SavePromoCodes(promoCodesList);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "SearchPromoCodes");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult ChangeEmail(string OldEmail, string NewEmail)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "OldEmail", OldEmail },{"NewEmail", NewEmail } };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.ChangeEmail(OldEmail, NewEmail);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "ChangeEmail");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        /// <summary>
        /// to terminate account using email address
        /// </summary>
        /// <param name="email">email address</param>
        /// <returns></returns>
        public booleanResult TerminationAccount(string email, string terminationReason = "")
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "email", email }, { "terminationReason", terminationReason } };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.TerminationAccount(email, terminationReason);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "TerminationAccount-ExternalApis");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        /// <summary>
        /// to get information about customer
        /// </summary>
        /// <param name="Email">email address</param>
        /// <returns></returns>
        public CustomerDetailsResponse GetCustomerDetails(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email }};
            CustomerDetailsResponse returnParam = new CustomerDetailsResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetCustomerDetails(Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetCustomerDetails");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public TerminationAccounts TerminationAccounts(List<AccountDetails> accounts)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "accounts", accounts } };
            var returnParam = new TerminationAccounts();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.TerminationAccounts(accounts);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "TerminationAccounts");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        /// <summary>
        /// Get registration info
        /// If registration is not exist - register
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>Registered customer info</returns>
        public GetRegistrationInfoResponse GetRegistrationInfo(string email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "email", email } };
            var returnParam = new GetRegistrationInfoResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetRegistrationInfo(email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetRegistrationInfo");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        /// <summary>
        /// Get number info
        /// </summary>
        /// <param name="msisdn">Phone number</param>
        /// <returns>Phone number info</returns>
        public GetNumberInfoResponse GetNumberInfo(string msisdn)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", msisdn } };
            var returnParam = new GetNumberInfoResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetNumberInfo(msisdn);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetNumberInfo");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        /// <summary>
        /// Reserve special number for customer
        /// </summary>
        /// <param name="email">Email</param>
        /// <param name="msisdn">Phone number</param>
        /// <param name="vanityLevel">Vanity level</param>
        /// <returns>Reservation response</returns>
        public ReserveNumberResponse ReserveNumber(string email, string msisdn, int vanityLevel)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", email }, { "MSISDN", msisdn }, { "VanityLevel", vanityLevel } };
            var returnParam = new ReserveNumberResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.ReserveNumber(email, msisdn, vanityLevel);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "ReserveNumber");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult ExtendNumberReservation(string MSISDN, string Email, int ExtensionPeriodinDays)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "MSISDN", MSISDN },{"Email", Email},{"ExtensionPeriodinDays", ExtensionPeriodinDays} };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.ExtendNumberReservation(MSISDN, Email, ExtensionPeriodinDays);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "ExtendNumberReservation");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult ReBookExpiredNumber(string expiredNumber, string email, int extensionPeriodinDays)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", email },{"expiredNumber",expiredNumber },{"extensionPeriodinDays",extensionPeriodinDays } };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.ReBookExpiredNumber(expiredNumber, email, extensionPeriodinDays);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "ReBookExpiredNumber");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult CancelInitialReservation(string MSISDN, string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "MSISDN", MSISDN },{"Email", Email} };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.CancelInitialReservation(MSISDN, Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "CancelInitialReservation");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public BookedNumberResponseV2 GetAllUserBookedNumbers(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email }};
            BookedNumberResponseV2 returnParam = new BookedNumberResponseV2();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetAllUserBookedNumbers(Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetUserBookedNumbers");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public BookedNumberResponseV2 GetUserBookedNumbersV2(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email }};
            BookedNumberResponseV2 returnParam = new BookedNumberResponseV2();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetUserBookedNumbersV2(Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetUserBookedNumbers");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        /// <summary>
        /// to get email address using phone number
        /// </summary>
        /// <param name="MSISDN">phone number</param>
        /// <returns></returns>
        public GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "MSISDN", MSISDN }};
            GetEmailByMsisdinResponse returnParam = new GetEmailByMsisdinResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetEmailByMsisdin(MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetEmailByMsisdin");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult ModifyCustomerScheduledAction(string email, eAction action, eScheduledAction scheduledAction, string autoResumePlanDate)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "email", email }};
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.ModifyCustomerScheduledAction(email, action, scheduledAction, autoResumePlanDate);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "ModifyCustomerScheduledAction");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public CustomerScheduledActionResponse GetCustomerScheduledActions(string email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "email", email }};
            CustomerScheduledActionResponse returnParam = new CustomerScheduledActionResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetCustomerScheduledActions(email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetCustomerScheduledActions");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        /// <summary>
        /// to cancel committed number
        /// </summary>
        /// <param name="MSISDN">phone number</param>
        /// <returns></returns>
        public booleanResult CancelCommitedNumber(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.CancelCommitedNumber(MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "CancelCommitedNumber");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public void OnbordingRefund(string email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", email } };
            booleanResult returnParam = new booleanResult() { Response = new ResponseResult() { IsSuccess = true } };
            using (Audit audit = new Audit(param, () => returnParam))
                try
                {
                    ExternalApisOperation.OnbordingRefund(email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "OnbordingRefund");
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;

                    throw ex;
                }
        }

        /// <summary>
        /// Getting a credit cards ids by emails
        /// </summary>
        /// <param name="emails">Emails for searching</param>
        /// <returns></returns>
        public GetCreditCardIDsByEmailsResponse GetCreditCardIDsByEmails(List<string> emails)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>
            {
                { "emails", emails }
            };
            var returnParam = new GetCreditCardIDsByEmailsResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetCreditCardIDsByEmails(emails);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetCreditCardIDsByEmails");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = new ValidationMsg()[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = new ValidationMsg()[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = new ValidationMsg()[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = new ValidationMsg()[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = new ValidationMsg()[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        /// <summary>
        /// to cancel scheduled actions
        /// </summary>
        /// <param name="email">email address</param>
        /// <param name="ScheduledAction">ScheduledAction type</param>
        /// <returns></returns>
        public booleanResult CancelScheduledActions(string email, eScheduledAction ScheduledAction)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "email", email }, {"ScheduledAction",ScheduledAction.ToString() } };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.CancelScheduledActions(email, ScheduledAction);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "CancelScheduledActions");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public GetOnboardingFulfillmentsResponse GetOnboardingFulfillments(string email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", email } };
            var Extra = new Dictionary<string, string> { { "Numberselection", "96657123456" } };
            GetOnboardingFulfillmentsResponse returnParam = new GetOnboardingFulfillmentsResponse();
            using (Audit audit = new Audit(param, () => returnParam))
                try
                {
                    returnParam = ExternalApisOperation.GetOnboardingFulfillments(email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetOnboardingFulfillments");

                    //returnParam.ListOf = new List<OnboardingFulfillment>();

                    //OnboardingFulfillment NumberSelection = new OnboardingFulfillment();
                    //NumberSelection.OnboardingItemType = "Number Selection";
                    //Item ListOfItems1 = new Item();
                    //ListOfItems1.Key = "60142";
                    //ListOfItems1.ExtraData = new Dictionary<string, string> { { "MSISDN", "966573890886" } };
                    //NumberSelection.ListOfItems = new List<Item>();
                    //NumberSelection.ListOfItems.Add(ListOfItems1);
                    //Item ListOfItems2 = new Item();
                    //ListOfItems2.ExtraData = new Dictionary<string, string> { { "Vanity level", "legendary" } };
                    //ListOfItems2.Key = "60142";
                    //NumberSelection.ListOfItems.Add(ListOfItems2);
                    //Item ListOfItems3 = new Item();
                    //ListOfItems3.ExtraData = new Dictionary<string, string> { { "Reservation Date", "2020-03-23 14:30:28.460" } };
                    //ListOfItems3.Key = "60142";
                    //NumberSelection.ListOfItems.Add(ListOfItems3);
                    //Item ListOfItems4 = new Item();
                    //ListOfItems4.ExtraData = new Dictionary<string, string> { { "Expiry Date", "2020-04-22 14:34:35.180" } };
                    //ListOfItems4.Key = "60142";
                    //NumberSelection.ListOfItems.Add(ListOfItems3);
                    //returnParam.ListOf.Add(NumberSelection);


                    //OnboardingFulfillment PlanSelection = new OnboardingFulfillment();
                    //PlanSelection.OnboardingItemType = "Plan Selection";
                    //Item ListOfItemsp = new Item();
                    //ListOfItemsp.Key = "78371";
                    //ListOfItemsp.ExtraData = new Dictionary<string, string> { { "plan Ids", "9,54" } };
                    //PlanSelection.ListOfItems = new List<Item>();
                    //PlanSelection.ListOfItems.Add(ListOfItemsp);131

                    //Item ListOfItemsp2 = new Item();
                    //ListOfItemsp2.ExtraData = new Dictionary<string, string> { { "promo Id", "7" } };
                    //ListOfItemsp2.Key = "78371";
                    //PlanSelection.ListOfItems.Add(ListOfItemsp2);

                    //returnParam.ListOf.Add(PlanSelection);

                    //OnboardingFulfillment AccountCreated = new OnboardingFulfillment();
                    //AccountCreated.OnboardingItemType = "Account Created";
                    //Item ListOfItemsA = new Item();
                    //ListOfItemsA.Key = "78371";
                    //ListOfItemsA.ExtraData = new Dictionary<string, string> { { "Email", "plan1002@mailinator.com" } };
                    //AccountCreated.ListOfItems = new List<Item>();
                    //AccountCreated.ListOfItems.Add(ListOfItemsA);

                    //Item ListOfItemspA2 = new Item();
                    //ListOfItemspA2.ExtraData = new Dictionary<string, string> { { "Registration Date", "2020-03-23 14:31:59.700" } };
                    //ListOfItemspA2.Key = "78371";
                    //AccountCreated.ListOfItems.Add(ListOfItemspA2);

                    //Item ListOfItemspA3 = new Item();
                    //ListOfItemspA3.ExtraData = new Dictionary<string, string> { { "Account Type", "Main Account" } };
                    //ListOfItemspA3.Key = "78371";
                    //AccountCreated.ListOfItems.Add(ListOfItemspA3);

                    //returnParam.ListOf.Add(AccountCreated);

                    //OnboardingFulfillment Payment = new OnboardingFulfillment();
                    //Payment.OnboardingItemType = "Payment";
                    //Item ListOfItemsPayment = new Item();
                    //ListOfItemsPayment.Key = null;
                    //ListOfItemsPayment.ExtraData = new Dictionary<string, string> { { "Amount", "1000" } };
                    //Payment.ListOfItems = new List<Item>();
                    //Payment.ListOfItems.Add(ListOfItemsPayment);

                    //Item ListOfItemspPayment2 = new Item();
                    //ListOfItemspPayment2.ExtraData = new Dictionary<string, string> { { "Payment Date", "2020-03-23 14:31:59.700" } };
                    //ListOfItemspPayment2.Key = null;
                    //Payment.ListOfItems.Add(ListOfItemspPayment2);
                    //returnParam.ListOf.Add(Payment);

                    //OnboardingFulfillment Delivery = new OnboardingFulfillment();
                    //Delivery.OnboardingItemType = "Delivery";
                    //Item ListOfItemsDelivery = new Item();
                    //ListOfItemsDelivery.Key = "464dd531-208f-464d-bae5-b7f32caa1c32";
                    //ListOfItemsDelivery.ExtraData = new Dictionary<string, string> { { "Request Time", "2020-03-23 14:31:59.700" } };
                    //Delivery.ListOfItems = new List<Item>();
                    //Delivery.ListOfItems.Add(ListOfItemsDelivery);

                    //Item ListOfItemspDelivery2 = new Item();
                    //ListOfItemspDelivery2.ExtraData = new Dictionary<string, string> { { "Driver Name", "Ahmad" } };
                    //ListOfItemspDelivery2.Key = "464dd531-208f-464d-bae5-b7f32caa1c32";
                    //NumberSelection.ListOfItems.Add(ListOfItemspDelivery2);

                    //Item ListOfItemspDelivery3 = new Item();
                    //ListOfItemspDelivery3.ExtraData = new Dictionary<string, string> { { "Request Status", "Delivered" } };
                    //ListOfItemspDelivery3.Key = "464dd531-208f-464d-bae5-b7f32caa1c32";
                    //Delivery.ListOfItems.Add(ListOfItemspDelivery3);


                    //returnParam.ListOf.Add(Delivery);

                    //OnboardingFulfillment SIMScan = new OnboardingFulfillment();
                    //SIMScan.OnboardingItemType = "SIM Scan";
                    //Item ListOfItemsSIMScan = new Item();
                    //ListOfItemsSIMScan.Key = "60537";
                    //ListOfItemsSIMScan.ExtraData = new Dictionary<string, string> { { "IMSI", "1009389634" } };
                    //SIMScan.ListOfItems = new List<Item>();
                    //SIMScan.ListOfItems.Add(ListOfItemsSIMScan);

                    //Item ListOfItemspSIMScan2 = new Item();
                    //ListOfItemspSIMScan2.ExtraData = new Dictionary<string, string> { { "Sim Type", "Ahmad" } };
                    //ListOfItemspSIMScan2.Key = "60537";
                    //SIMScan.ListOfItems.Add(ListOfItemspDelivery2);




                    //returnParam.ListOf.Add(SIMScan);



                    return returnParam;



                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
        }

        public booleanResult InvalidateFulfilledOnboarding(string Email, string OnboardingItemType, string Key)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "email", Email },{"OnboardingItemType",OnboardingItemType },{"Key",Key } };

            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    //ExternalApisOperation opration = new ExternalApisOperation();
                    returnParam = ExternalApisOperation.InvalidateFulfilledOnboarding(Email, OnboardingItemType, Key);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "InvalidateFulfilledOnboarding");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public DevicePropertiesResponse GetDevicePropertyByDeviceId(string deviceId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "deviceId", deviceId }};

            DevicePropertiesResponse returnParam = new DevicePropertiesResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                   
                    returnParam = ExternalApisOperation.GetDevicePropertyByDeviceId(deviceId);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetDevicePropertyByDeviceId");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public DevicePropertiesResponse GetDevicePropertyByEmail(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "email", Email }};

            DevicePropertiesResponse returnParam = new DevicePropertiesResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    
                    returnParam = ExternalApisOperation.GetDevicePropertyByEmail(Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetDevicePropertyByEmail");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public CustomerDetailsAllStatusResponse GetCustomerDetailsAllStatus(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email }};
            CustomerDetailsAllStatusResponse returnParam = new CustomerDetailsAllStatusResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetCustomerDetailsAllStatus(Email);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetCustomerDetails");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        public GetEligibilityDetails GetEligibilityDetails(string Email , DateTime FromDate, DateTime ToDate )
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "Email", Email } , { "FromDate", FromDate}, {"ToDate",ToDate } };
            GetEligibilityDetails returnParam = new GetEligibilityDetails();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                   
                    returnParam = ExternalApisOperation.GetEligibilityDetails(Email, FromDate, ToDate);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetEligibilityDetails");
                    //returnParam.EligibilityDetail = new List<EligibilityDetail>()
                    //{
                    //    new EligibilityDetail
                    //    {
                    //        Email="promoesim00009@mailinator.com",
                    //        BookedNumber="966573993265",
                    //        ReservationDate=Convert.ToDateTime("2020-10-22 17:10:14.010"),
                    //        ReservationState="Commit",
                    //        ActivationState="Active",
                    //        Name="Test",
                    //        ContactNumber="966573993265",
                    //        CityID="1",
                    //        IDNumber="2000000006",
                    //        IDType="I",
                    //        IsEligible=true,
                    //        NationalityID="321",

                    //    },
                    //    new EligibilityDetail
                    //    {
                    //        Email="uattest01234@mailinator.com",
                    //        BookedNumber="966573993321",
                    //        ReservationDate=Convert.ToDateTime("2020-10-21 17:10:14.010"),
                    //        ReservationState="Cancel",
                    //        ActivationState="NotActive",
                    //        Name="Test2",
                    //        ContactNumber="966573993300",
                    //        CityID="1",
                    //        IDNumber="2000000006",
                    //        IDType="I",
                    //        IsEligible=true,
                    //        NationalityID="321",
                    //    },
                    //     new EligibilityDetail
                    //    {
                    //        Email="plan1000001@mailinator.com",
                    //        BookedNumber="966573993039",
                    //        ReservationDate=Convert.ToDateTime("2020-10-20 17:10:14.010"),
                    //        ReservationState="initial",
                    //        ActivationState="NotActive",
                    //        Name="Test2",
                    //        ContactNumber="966573993039",
                    //        CityID=string.Empty,
                    //        IDNumber=string.Empty,
                    //        IDType=string.Empty,
                    //        IsEligible=false,
                    //        NationalityID=string.Empty,
                    //    },


                    //};
                    //returnParam.Response.IsSuccess = true;
                    //returnParam.Response.Code = 8;
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public PaymentTransactionsLogs GetPaymentTransactions(string FromDate, string ToDate, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "fromDate", FromDate }, { "toDate", ToDate }, { "MSISDN", MSISDN } };
            PaymentTransactionsLogs returnParam = new PaymentTransactionsLogs();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetPaymentTransactions(FromDate, ToDate, MSISDN);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetPaymentTransactionsHistory");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }


        #region Methods :: OffersDetails
        public booleanResult AddOfferDetails(int PromotionId, string PluginCode, string OfferType, string GroupName, string PreRequisite, bool IsAdvertising, string NavigationKey)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "PromotionId", PromotionId }, { "PluginCode", PluginCode }, { "OfferType", OfferType }, { "GroupName", GroupName }, { "PreRequisite", PreRequisite }, { "IsAdvertising", IsAdvertising }, { "NavigationKey", NavigationKey } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.AddOfferDetails(PromotionId, PluginCode, OfferType, GroupName, PreRequisite, IsAdvertising, NavigationKey);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "AddOfferDetails");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public booleanResult DeleteOfferDetails(int PromotionId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Id", PromotionId } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.DeleteOfferDetails(PromotionId);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DeleteOfferDetails");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public GetOffersDetailsResponse GetOffersDetails()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            GetOffersDetailsResponse returnParam = new GetOffersDetailsResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.GetOffersDetails();
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GetOffersDetails");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
        #endregion


        public booleanResult BlockSIM(string MSISDN, bool block)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } ,{ "block", block } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.BlockSIM(MSISDN, block);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "BlockSIM");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public UpdateUserIdentityResponse UpdateUserIdentity(UserIdentitys UserIdentity)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "UserIdentity", UserIdentity } };
            UpdateUserIdentityResponse returnParam = new UpdateUserIdentityResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    returnParam = ExternalApisOperation.UpdateUserIdentity(UserIdentity);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "UpdateUserIdentity");
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
    }
}