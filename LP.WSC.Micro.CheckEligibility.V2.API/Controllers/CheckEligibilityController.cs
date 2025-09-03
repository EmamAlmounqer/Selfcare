using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.CheckEligibility;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.CheckEligibility.V2.API.Controllers
{
    [RoutePrefix("")]
    public class CheckEligibilityController : ApiControllerMaster
    {
        #region API validation MSG
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-29, "General error.")]
        #endregion
        [Route("CheckEligibility")]
        [HttpPost]
        public CheckEligibilityV2Response CheckEligibilityV2(string IDNumber, string IDType, string NationalityID, string CityId, string ContactNumber, string PassportID, string iSOCode/*, string borderID*/)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "IDNumber", IDNumber }, { "IDType", IDType }, { "NationalityID", NationalityID }, { "CityId", CityId }, { "ContactNumber", ContactNumber }, { "PassportID", PassportID }, { "iSOCode", iSOCode }/*, { "borderID", borderID } */};
            CheckEligibilityV2Response returnParam = new CheckEligibilityV2Response();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CheckEligibilitOperation activationOperation = new CheckEligibilitOperation())
                    {
                        returnParam = activationOperation.CheckEligibility(IDNumber, IDType, NationalityID, CityId, ContactNumber, PassportID, iSOCode);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CheckEligibilityV2");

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
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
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
                    return SendResponse(returnParam, HttpStatusCode.OK);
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

        #region API validation MSG
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("IsEligibleForAbsher")]
        [HttpPost]
        public IsEligibleForAbsherResponse IsEligibleForAbsher()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            IsEligibleForAbsherResponse returnParam = new IsEligibleForAbsherResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CheckEligibilitOperation activationOperation = new CheckEligibilitOperation())
                    {
                        returnParam = activationOperation.IsEligibleForAbsher();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "IsEligibleForAbsher");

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
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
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
                    return SendResponse(returnParam, HttpStatusCode.OK);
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
        //#region API validation MSG
        //[APIResponse(-29, "General error.")]
        //#endregion
        //[Route("Type")]
        //[HttpGet]
        //public GetTypeResponse GetType()
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { };

        //    GetTypeResponse returnParam = new GetTypeResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {

        //            using (CheckEligibilitOperation checkEligibilitOperation = new CheckEligibilitOperation())
        //            {
        //                returnParam = checkEligibilitOperation.GetType();
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetType");
        //            }


        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}

        //#region API validation MSG
        //[APIResponse(-29, "General error.")]
        //#endregion
        //[Route("Nationalities")]
        //[HttpGet]
        //public NationalitiesResponse GetNationalities(string IdType)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { };

        //    NationalitiesResponse returnParam = new NationalitiesResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (CheckEligibilitOperation checkEligibilitOperation = new CheckEligibilitOperation())
        //            {
        //                returnParam = checkEligibilitOperation.GetNationalities(IdType);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetNationalities");

        //            }

        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}

        //#region API validation MSG
        //[APIResponse(-29, "General error.")]
        //#endregion
        //[Route("Cities")]
        //[HttpGet]
        //public CitiesResponse GetCities()
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { };

        //    CitiesResponse returnParam = new CitiesResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {


        //            using (CheckEligibilitOperation checkEligibilitOperation = new CheckEligibilitOperation())
        //            {
        //                returnParam = checkEligibilitOperation.GetCities();
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetCities");

        //            }

        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}

        #region API validation MSG
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("IsEligibleForPostpaid")]
        [HttpPost]
        public IsEligibleForPostpaidResponse IsEligibleForPostpaid(string MSISDN = "", string PPLCode = "", string FirstName = null, string LastName = null, DateTime? DateOfBirth = null, int? MaritalStatus = null, int? Gender = null, string Residence = null, string Nationality = null, string PhoneNumber = null)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "PPLCode", PPLCode }, { "FirstName", FirstName }, { "LastName", LastName }, { "DateOfBirth", DateOfBirth }, { "MaritalStatus", MaritalStatus }, { "Gender", Gender }, { "Residence", Residence }, { "Nationality", Nationality }, { "PhoneNumber", PhoneNumber } };
            IsEligibleForPostpaidResponse returnParam = new IsEligibleForPostpaidResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CheckEligibilitOperation activationOperation = new CheckEligibilitOperation())
                    {
                        returnParam = activationOperation.IsEligibleForPostPaid(MSISDN, PPLCode, FirstName, LastName, DateOfBirth ?? DateTime.Now, MaritalStatus, Gender, Residence, Nationality, PhoneNumber);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "IsEligibleForPostpaid");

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
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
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
                    return SendResponse(returnParam, HttpStatusCode.OK);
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



        #region API validation MSG
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("MaritalStatusesAndGenders")]
        [HttpGet]
        public MaritalStatusesAndGendersResponse MaritalStatusesAndGenders()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            MaritalStatusesAndGendersResponse returnParam = new MaritalStatusesAndGendersResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CheckEligibilitOperation checkEligibilitOperation = new CheckEligibilitOperation())
                    {
                        returnParam = checkEligibilitOperation.GetMaritalStatuses();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "MaritalStatusesAndGenders");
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
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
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
                    return SendResponse(returnParam, HttpStatusCode.OK);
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

        #region API validation MSG
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("SimDeliveryOptionsbyID")]
        [HttpGet]
        public SIMDeloveryOptionsResponse SimDeliveryOptionsbyID()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            SIMDeloveryOptionsResponse returnParam = new SIMDeloveryOptionsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CheckEligibilitOperation checkEligibilitOperation = new CheckEligibilitOperation())
                    {
                        returnParam = checkEligibilitOperation.SimDeliveryOptionsbyID();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SimDeliveryOptionsbyID");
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
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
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
                    return SendResponse(returnParam, HttpStatusCode.OK);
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
