using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetRoamingPlansV2;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetRoamingPlans.API.Controllers
{
    [RoutePrefix("")]

    public class GetRoamingPlansController : ApiControllerMaster
    {
        [Route("Data")]
        [HttpGet]
        public RomaingRatingResponse Data()
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };

            RomaingRatingResponse returnParam = new RomaingRatingResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetRoamingPlansOperation opration = new GetRoamingPlansOperation())
                    {
                        returnParam = opration.GetRoamingDataPlans();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetRoamingDataPlans");
                        //  return returnParam;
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
        //[Route("Current")]
        //[HttpGet]
        //public CurrentPlansResponse Current(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { };
        //    CurrentPlansResponse returnParam = new CurrentPlansResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (GetRoamingPlansOperation opration = new GetRoamingPlansOperation())
        //            {
        //                returnParam = opration.GetCurrentRoamingDataPlans(MSISDN);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetCurrentRoamingDataPlans");
        //                // return returnParam;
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
        [Route("PreDefined")]
        [HttpGet]
        public AvailableRoamingPack PreDefined(string ProductCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ProductCode", ProductCode } };
            AvailableRoamingPack returnParam = new AvailableRoamingPack();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetRoamingPlansOperation opration = new GetRoamingPlansOperation())
                    {
                        //returnParam = opration.GetCurrentRoamingDataPlans(MSISDN);

                        returnParam = new AvailableRoamingPack
                        {
                            Response = new ResponseResult { Code = 8, IsSuccess = true },
                            RoamingPackages = new List<RoamingPack>
                        {
                            new RoamingPack {
                                Code = "Roaming1",
                                Countries = new List<string>  {"ISO3", "ISO2"},
                                Price = 250,
                                Validity ="30",
                                ZonesIDs = new List<string> {"1","2","3" },
                                Services = new List<RoamingPLan> {
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 44,
                                        Name = "Roaming Daily 100MB",
                                        Price = 105,
                                        PriceVATExc= 105 ,
                                        Type = "DATA_ROM",
                                        Unit = "BYTES",
                                        Validity = "1",
                                        Value = 104857600,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-OUT-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-IN-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    }

                                }
                            },
                            new RoamingPack {
                                Code = "Roaming2",
                                Countries = new List<string>  {"ISO3", "ISO2"},
                                Price = 250,
                                Validity ="30",
                                ZonesIDs = new List<string>  {"1","2","3" },
                                 Services = new List<RoamingPLan> {
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 44,
                                        Name = "Roaming Daily 100MB",
                                        Price = 105,
                                        PriceVATExc= 105 ,
                                        Type = "DATA_ROM",
                                        Unit = "BYTES",
                                        Validity = "1",
                                        Value = 104857600,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-OUT-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-IN-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    }

                                }

                            },

                        }
                        };
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetRoamingPreDefinedPlans");
                        //return returnParam;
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
        [Route("Available")]
        [HttpGet]
        public AvailableRoamingPack Available(string ProductCode, string CountryCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ProductCode", ProductCode },{ "CountryCode", CountryCode } };
            AvailableRoamingPack returnParam = new AvailableRoamingPack();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetRoamingPlansOperation opration = new GetRoamingPlansOperation())
                    {
                        //returnParam = opration.GetCurrentRoamingDataPlans(MSISDN);

                        returnParam = new AvailableRoamingPack
                        {
                            Response = new ResponseResult { Code = 8, IsSuccess = true },
                            RoamingPackages = new List<RoamingPack>
                        {
                            new RoamingPack {
                                Code = "Roaming1",
                                Countries = new List<string>  {"ISO3", "ISO2"},
                                Price = 250,
                                Validity ="30",
                                ZonesIDs = new List<string>  {"1","2","3" },
                                Services = new List<RoamingPLan> {
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 44,
                                        Name = "Roaming Daily 100MB",
                                        Price = 105,
                                        PriceVATExc= 105 ,
                                        Type = "DATA_ROM",
                                        Unit = "BYTES",
                                        Validity = "1",
                                        Value = 104857600,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-OUT-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-IN-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    }

                                }
                            },
                            new RoamingPack {
                                Code = "Roaming2",
                                Countries =  new List<string> {"ISO3", "ISO2"},
                                Price = 250,
                                Validity ="30",
                                ZonesIDs = new List<string>  {"1","2","3" },
                                 Services = new List<RoamingPLan> {
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 44,
                                        Name = "Roaming Daily 100MB",
                                        Price = 105,
                                        PriceVATExc= 105 ,
                                        Type = "DATA_ROM",
                                        Unit = "BYTES",
                                        Validity = "1",
                                        Value = 104857600,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-OUT-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new RoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-IN-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    }

                                }

                            },

                        }
                        };
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetRoamingAvailablePlans");
                        // return returnParam;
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
        [Route("Current")]
        [HttpGet]
        public SubscripedRoamingPacks Current(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            SubscripedRoamingPacks returnParam = new SubscripedRoamingPacks();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetRoamingPlansOperation opration = new GetRoamingPlansOperation())
                    {
                        //returnParam = opration.GetCurrentRoamingDataPlans(MSISDN);

                        returnParam = new SubscripedRoamingPacks
                        {
                            Response = new ResponseResult { Code = 8, IsSuccess = true },
                            SubscripedRoamingPack = new List<SubscripedRoamingPack>
                        {
                            new SubscripedRoamingPack {
                                Code = "Roaming1",
                                Countries =  new List<string>  {"ISO3", "ISO2"},
                                Price = 250,
                                Validity ="30",
                                ZonesIDs = new List<string>  {"1","2","3" },

                                Services = new List<SubscripedRoamingPLan> {
                                    new SubscripedRoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 44,
                                        Name = "Roaming Daily 100MB",
                                        Price = 105,
                                        PriceVATExc= 105 ,
                                        Type = "DATA_ROM",
                                        Unit = "BYTES",
                                        Validity = "1",
                                        Value = 104857600,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new SubscripedRoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-OUT-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new SubscripedRoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-IN-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    }

                                }
                            },
                            new SubscripedRoamingPack {
                                Code = "Roaming2",
                                Countries = new List<string>  {"ISO3", "ISO2"},
                                Price = 250,
                                Validity ="30",
                                ZonesIDs = new List<string>  {"1","2","3" },
                                 Services = new List<SubscripedRoamingPLan> {
                                    new SubscripedRoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 44,
                                        Name = "Roaming Daily 100MB",
                                        Price = 105,
                                        PriceVATExc= 105 ,
                                        Type = "DATA_ROM",
                                        Unit = "BYTES",
                                        Validity = "1",
                                        Value = 104857600,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new SubscripedRoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-OUT-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    },
                                    new SubscripedRoamingPLan {
                                        ChargingType = "NonRenewableBundle",
                                        ID = 45,
                                        Name = "Roaming 3Days 300Minutes",
                                        Price = 145,
                                        PriceVATExc= 145 ,
                                        Type = "VOICE-IN-ROM",
                                        Unit = "MilliSeconds",
                                        Validity = "1",
                                        Value = 3001290,
                                        VATPercentage = (decimal)0.05,
                                        ZoneIDs = new List<int> {1,2,3 }
                                    }

                                }

                            },

                        }
                        };
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetRoamingCurrentPlans");
                        // return returnParam;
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
        [Route("subscription")]
        [HttpPost]
        public SubscripeRoamingResponse subscription(string PlanIDs, string CountryCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "PlanIDs", PlanIDs },{ "CountryCode", CountryCode } };
            SubscripeRoamingResponse returnParam = new SubscripeRoamingResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetRoamingPlansOperation opration = new GetRoamingPlansOperation())
                    {
                        //returnParam = opration.GetCurrentRoamingDataPlans(MSISDN);

                        returnParam.Response = new ResponseResult { Code = 8, IsSuccess = true };

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RoamingSubscription");
                        // return returnParam;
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
