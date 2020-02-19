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
	}
}