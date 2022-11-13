using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using System.ServiceModel.Activation;
using System.ServiceModel;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.Family.DataContract;
using System.Configuration;

namespace LP.WSC.Micro.Family.V2.Controllers
{
    [RoutePrefix("")]
    public class FamilyController : ApiControllerMaster
    {
        public int IoTDevicesPricing = Convert.ToInt32(ConfigurationManager.AppSettings.Get("IoTDevicesPricing"));
        //[Route("Register")]
        //[HttpPost]
        //public booleanResult Register(string Email)
        //{
        //    string lang = "en";
        //    string ChannelID = HttpClientContext.Get("ChannelID");
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object>();
        //    param.Add("Email", Email);
        //    param.Add("lang", lang ?? string.Empty);
        //    param.Add("ChannelID", ChannelID ?? string.Empty);

        //    booleanResult returnParam = new booleanResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            FamilyOperation wscOperation = new FamilyOperation();

        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "Register");
        //            returnParam = wscOperation.Register(Email, lang, ChannelID);
        //            // return returnParam;

        //        }
        //        catch (Exception ex)

        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.thisEmailAlreadyExistInCRM].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            //booleanResult result = new booleanResult();
        //            //LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            //result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
        //            //return result;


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

        #region API Validation MSG
        [APIResponse(-2001, "Illegal Format For Phone Number.")]
        [APIResponse(-2002, "Phone Number Already Reserved.")]
        [APIResponse(-2015, "Phone Number Already Reserved But Not Commitd.")]
        [APIResponse(-2004, "This number is no longer available.")]
        [APIResponse(-2014, "Vanity Level Is Not Supported.")]
        [APIResponse(-2016, "you have pending reservations.")]
        [APIResponse(-3, "Not registered in WSC.")]
        [APIResponse(-204, "Email not verfied and password not set.")]
        [APIResponse(-2003, "you reached the max of Booked Numbers For This Email.")]
        [APIResponse(-102, "Virgin-Device-Id Or SessionID should be provided.")]
        [APIResponse(-101, "This Email already Exists.")]
        [APIResponse(-7203, "There is No Main Number for this User.")]
        [APIResponse(-362, "This Customer Has Active Number.")]
        [APIResponse(-1000, "Unknown error.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [HttpPost]
        [Route("RandomNumber")]
        public ReservationRandomDetailsResponse ReserveRandom(string Email, string process)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", Email }, { "process", process } };
            ReservationRandomDetailsResponse returnParam = new ReservationRandomDetailsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (FamilyOperation opration = new FamilyOperation())
                    {

                        returnParam = opration.ReservRandomNumber(Email, process);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "FamilyReserveRandomNumber");
                        //// return returnParam;

                        // //  var statusCode = returnParam. == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        // return SendResponse(returnParam, HttpStatusCode.OK);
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

        #region API Validation MSG
        [APIResponse(-2001, "Illegal Format For Phone Number.")]
        [APIResponse(-2002, "Phone Number Already Reserved.")]
        [APIResponse(-2004, "This number is no longer available.")]
        [APIResponse(-2014, "Vanity Level Is Not Supported.")]
        [APIResponse(-2016, "you have pending reservations.")]
        [APIResponse(-3, "Not registered in WSC.")]
        [APIResponse(-204, "Email not verfied and password not set.")]
        [APIResponse(-2003, "you reached the max of Booked Numbers For This Email.")]
        [APIResponse(-102, "Virgin-Device-Id Or SessionID should be provided.")]
        [APIResponse(-557, "the vanity number is not match with the paid plan.")]
        [APIResponse(-35, "Incorrect Phone Number.")]
        [APIResponse(-101, "This Email already Exists.")]
        [APIResponse(-362, "This Customer Has Active Number.")]
        [APIResponse(-1000, "Unknown error.")]
        #endregion
        [HttpPost]
        [Route("ReserveNumber")]
        public ReservationResponse Reservation(string MSISDN, string Email, string process)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "Email", Email },{ "process" , process } };
            ReservationResponse returnParam = new ReservationResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (FamilyOperation opration = new FamilyOperation())
                    {
                        returnParam = opration.Reservation(MSISDN, Email, process);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "FamilyReservation");
                        //   // return returnParam;
                        ////   var statusCode = returnParam == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        //   return SendResponse(returnParam, HttpStatusCode.OK);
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

        /// <summary>
        /// to commit reservation 
        /// </summary>
        /// <param name="bookingCode">number booking reference</param>
        /// <returns></returns>
        //[Route("commitNumber")]
        //[HttpPost]
        //public CommitResult commitReservation(string bookingCode)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "bookingCode", bookingCode } };
        //    CommitResult returnParam = new CommitResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (FamilyOperation opration = new FamilyOperation())
        //            {
        //                returnParam = opration.commitReservation(bookingCode.Split(',').ToList());
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "commitReservation");
        //                //return returnParam;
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

        //[Route("RemoveBooking")]
        //[HttpPost]
        //public booleanResult RemoveBooking(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object>();
        //    // param.Add("Email", Email);
        //    param.Add("MSISDN", MSISDN ?? string.Empty);
        //    booleanResult returnParam = new booleanResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            FamilyOperation wscOperation = new FamilyOperation();

        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "RemoveBooking");
        //            returnParam = wscOperation.RemoveBooking(MSISDN.Split(',').ToList());
        //            // returnParam = new booleanResult { Response = new ResponseResult { Code = 8, IsSuccess = true, SuccessMessage = "Success" } };
        //            // return returnParam;

        //        }
        //        catch (Exception ex)

        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = returnParam.Response;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            //booleanResult result = new booleanResult();
        //            //LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            //result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
        //            //return result;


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

        //[Route("UpdateTagName")]
        //[HttpPost]
        //public booleanResult UpdateTagName(string MSISDN, string Email, string TagName)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object>();
        //    param.Add("Email", Email);
        //    param.Add("MSISDN", MSISDN ?? string.Empty);
        //    param.Add("TagName", TagName ?? string.Empty);
        //    booleanResult returnParam = new booleanResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            FamilyOperation wscOperation = new FamilyOperation();

        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "FamilyUpdateTagName");
        //            returnParam = wscOperation.UpdateTagName(MSISDN, Email, TagName);
        //            // return returnParam;

        //        }
        //        catch (Exception ex)

        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = returnParam.Response;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            //booleanResult result = new booleanResult();
        //            //LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            //result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
        //            //return result;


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

        //[Route("SetPrimary")]
        //[HttpPost]
        //public booleanResult SetPrimary(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object>();
        //    param.Add("MSISDN", MSISDN ?? string.Empty);
        //    booleanResult returnParam = new booleanResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (FamilyOperation opration = new FamilyOperation())
        //            {
        //                returnParam = opration.SetPrimary(MSISDN);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "commitReservation");
        //                //return returnParam;
        //            }
        //        }


        //        catch (Exception ex)

        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = returnParam.Response;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            //booleanResult result = new booleanResult();
        //            //LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            //result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
        //            //return result;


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

        //[Route("RequestTopUP")]
        //[HttpPost]
        //public booleanResult RequestTopUP(string MSISDN, int Amount)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object>();
        //    param.Add("MSISDN", MSISDN ?? string.Empty);
        //    booleanResult returnParam = new booleanResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (FamilyOperation opration = new FamilyOperation())
        //            {
        //                returnParam = opration.RequestTopUP(MSISDN, Amount);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "commitReservation");
        //                //return returnParam;
        //            }
        //        }


        //        catch (Exception ex)

        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            returnParam.Response = returnParam.Response;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            //booleanResult result = new booleanResult();
        //            //LP.WSC.Core.Logs.Logs.Error(ex, null);
        //            //result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
        //            //return result;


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

        #region API Validation MSG

        #endregion
        [HttpGet]
        [Route("IoTDevicesPricingList")]
        public List<IOTDvice> GetIoTDevicesPricingList()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            List<IOTDvice> returnParam = new List<IOTDvice>();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))

                try
                {
                    using (FamilyOperation opration = new FamilyOperation())
                    {
                        returnParam = new List<IOTDvice>
                        {
                            new IOTDvice
                            {
                                Count=1,
                                Price=IoTDevicesPricing
                            },
                            new IOTDvice
                            {
                              Count=2,
                              Price=(IoTDevicesPricing)*2
                            },
                            new IOTDvice
                            {
                              Count=3,
                              Price=(IoTDevicesPricing)*3
                            }
                        };

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Reservation");

                        return returnParam;
                        ////   var statusCode = returnParam == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        //   return SendResponse(returnParam, HttpStatusCode.OK);
                    }
                }

                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    ////returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    ////faildresponse = new WebAPIResponse();
                    ////faildresponse.ErrorCode = returnParam.Response.Code;
                    ////faildresponse.ErrorMessage = ex.Message;
                    //SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    //LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    //returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    //faildresponse = new WebAPIResponse();
                    //faildresponse.ErrorCode = returnParam.Response.Code;
                    //faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    //SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    //returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    //faildresponse = new WebAPIResponse();
                    //faildresponse.ErrorCode = returnParam.Response.Code;
                    //faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    //SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    //returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //faildresponse = new WebAPIResponse();
                    //faildresponse.ErrorCode = returnParam.Response.Code;
                    //faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    //SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    //returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

            //if (returnParam.Response.Code == 8)
            //    return SendResponse(returnParam, HttpStatusCode.OK);
            //else
            //{
            //    faildresponse = new WebAPIResponse();
            //    faildresponse.ErrorCode = returnParam.Response.Code;
            //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
            //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
            return returnParam;
            //}
        }


        [Route("SaveSelectedPlan")]
        [HttpPost]
        public booleanResult SaveSelectedPlan(string selectedSubscriptionTypeIDs, string PromotionCodes, string ProductCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("selectedSubscriptionTypeIDs", selectedSubscriptionTypeIDs);
            param.Add("PromotionCodes", PromotionCodes);
            param.Add("ProductCode", ProductCode);
            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (FamilyOperation opration = new FamilyOperation())
                    {
                        returnParam = opration.SaveSelectedPlan(selectedSubscriptionTypeIDs, PromotionCodes, ProductCode);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "FamilySaveSelectedPlan");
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

