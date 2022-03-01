using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetCountryTranslation;
using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using System.Web.Http;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetCountryTranslation.API.Controllers
{
	public class GetCountryTranslationController : ApiControllerMaster
	{
		#region API Validation MSG
		[APIResponse(-7058, "Not found any data.")]
		#endregion
		[Route("CountryTranslation")]
		[HttpGet]
		public GetCountryTranslationResponse CountryTranslation(string iso3, string language)
		{
			Dictionary<string, object> outParam = new Dictionary<string, object>();
			Dictionary<string, object> param = new Dictionary<string, object> { { "iso3", iso3 }, { "language", language } };
			GetCountryTranslationResponse returnParam = new GetCountryTranslationResponse();
			WebAPIResponse faildresponse;
			using (Audit audit = new Audit(param, () => returnParam))
			{
				try
				{
					using (GetCountryTranslationOperation opration = new GetCountryTranslationOperation())
					{
						returnParam = opration.GetCountryTranslation(iso3, language);
						outParam.Add("returnParam", returnParam);
						audit.NotifyOutputParameters(outParam, "", "GetCountryTranslation");
					}
				}
				catch (FaultException ex)
				{
					LP.WSC.Core.Logs.Logs.Error(ex, null);
					returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
					faildresponse = new WebAPIResponse();
					faildresponse.ErrorCode = returnParam.Response.Code;
					faildresponse.ErrorMessage = ex.Message;
					SendResponse(faildresponse, HttpStatusCode.InternalServerError);
				}
				catch (SessionTimeOutException ex)
				{
					LP.WSC.Core.Logs.Logs.Error(ex, null);
					returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
					faildresponse = new WebAPIResponse();
					faildresponse.ErrorCode = returnParam.Response.Code;
					faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
					SendResponse(faildresponse, HttpStatusCode.Unauthorized);
				}
				catch (UnAuthorizedException ex)
				{
					returnParam.Response = (new ValidationMsg())[ex._ResponseCode].Result;
					faildresponse = new WebAPIResponse();
					faildresponse.ErrorCode = returnParam.Response.Code;
					faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
					SendResponse(faildresponse, HttpStatusCode.Unauthorized);
				}
				catch (LoginIdExpireException)
				{
					returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
					faildresponse = new WebAPIResponse();
					faildresponse.ErrorCode = returnParam.Response.Code;
					faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
					SendResponse(faildresponse, HttpStatusCode.Unauthorized);
				}
				catch (Exception ex)
				{
					returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
					LP.WSC.Core.Logs.Logs.Error(ex, null);
				}
				if (returnParam.Response.Code == 8)
				{
					return SendResponse(returnParam, HttpStatusCode.OK);
				}
				else
				{
					faildresponse = new WebAPIResponse();
					faildresponse.ErrorCode = returnParam.Response.Code;
					faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
					SendResponse(faildresponse, HttpStatusCode.InternalServerError);
					return returnParam;
				}
			}
		}
	}
}