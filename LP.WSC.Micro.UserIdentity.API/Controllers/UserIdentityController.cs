using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using System.ServiceModel;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.UserIdentity;
using LP.WSC.Micro.UserIdentity.API;

namespace LP.WSC.Micro.UserIdentity.Controllers
{
    [RoutePrefix("")]
    public class UserIdentityController : ApiControllerMaster
    {
        #region API Validation MSG       
        [APIResponse(-7150, "Invalid ID Type.")]
        [APIResponse(-7260, "Invalid NationalityID.")]
        [APIResponse(-7254, "You are not allowed to change the data for identity.")]
        [APIResponse(-7259, "Failed DMS Integration.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("OCRData")]
        [HttpPost]
        public OCRDataResponse OCRData(string IDNumber, int IDType, string FirstName, string SecondName, string ThirdName, string LastName, string NationalityID, string NationalityName, DateTime DateOfBirth, DateTime ExpiryDate, int? Gender, [FromBody] string Signature, string PACINumber = "", string ContactNumber = "", bool IsUpdate = false)
        {
            var param = new Dictionary<string, object>();
            param.Add("IDNumber", IDNumber);
            param.Add("IDType", IDType);
            param.Add("FirstName", FirstName);
            param.Add("SecondName", SecondName);
            param.Add("ThirdName", ThirdName);
            param.Add("LastName", LastName);
            param.Add("NationalityID", NationalityID);
            param.Add("NationalityName", NationalityName);
            param.Add("DateOfBirth", DateOfBirth);
            param.Add("ExpiryDate", ExpiryDate);
            param.Add("Gender", Gender);
            param.Add("Signature", Signature);
            param.Add("PACINumber", PACINumber);
            param.Add("ContactNumber", ContactNumber);
            param.Add("IsUpdate", IsUpdate);

            var outParam = new Dictionary<string, object>();
            OCRDataResponse returnParam = new OCRDataResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (UserIdentityOperation userIdentityOperation = new UserIdentityOperation())
                    {
                        returnParam = userIdentityOperation.OCRData(IDNumber, IDType, FirstName, SecondName, ThirdName, LastName, NationalityID, NationalityName, DateOfBirth, ExpiryDate, Gender, Signature, PACINumber, ContactNumber,IsUpdate);

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UserIdentityOCRData");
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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
        [APIResponse(-7257, "Invalid Base64, please make sure to send image.")]
        [APIResponse(-7254, "You are not allowed to change the data for identity.")]
        [APIResponse(-7256, "Identity is not added.")]
        [APIResponse(-7259, "Failed DMS Integration.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("OCRImages")]
        [HttpPost]
        public OCRImagesResponse OCRImages(OCRImagesAttr obj)
        {
            var param = new Dictionary<string, object>();
            param.Add("FrontPageDocument", obj.FrontPageDocument);
            param.Add("BackPageDocument", obj.BackPageDocument);

            var outParam = new Dictionary<string, object>();
            OCRImagesResponse returnParam = new OCRImagesResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (UserIdentityOperation userIdentityOperation = new UserIdentityOperation())
                    {
                        returnParam = userIdentityOperation.OCRImages(obj.FrontPageDocument, obj.BackPageDocument);

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UserIdentityOCRImages");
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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
        [APIResponse(-7257, "Invalid Base64, please make sure to send image.")]
        [APIResponse(-7254, "You are not allowed to change the data for identity.")]
        [APIResponse(-7256, "Identity is not added.")]
        [APIResponse(-7259, "Failed DMS Integration.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("Signature")]
        [HttpPost]
        public SignatureResponse Signature([FromBody] string UserSignature)
        {
            var param = new Dictionary<string, object>();
            param.Add("UserSignature", UserSignature);

            var outParam = new Dictionary<string, object>();
            SignatureResponse returnParam = new SignatureResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (UserIdentityOperation userIdentityOperation = new UserIdentityOperation())
                    {
                        returnParam = userIdentityOperation.Signature(UserSignature);

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UserIdentitySignature");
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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
        [APIResponse(-7258, "No UserSignature data.")]
        [APIResponse(-7255, "No identity data.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-29, "General error.")]
        #endregion
        [Route("CheckEligiiblityStatus")]
        [HttpGet]
        public CheckEligiiblityStatusResponse CheckEligiiblityStatus()
        {
            var param = new Dictionary<string, object>();

            var outParam = new Dictionary<string, object>();
            CheckEligiiblityStatusResponse returnParam = new CheckEligiiblityStatusResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (UserIdentityOperation userIdentityOperation = new UserIdentityOperation())
                    {
                        returnParam = userIdentityOperation.CheckEligiiblityStatus();

                        //returnParam.IsEligible = true;
                        //returnParam.IdType = "Kuwaiti ID";
                        //returnParam.Nationalitydescription = "Kuwait";
                        //returnParam.IdNumber = "78879789798789";
                        //returnParam.Age = "30";

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UserIdentityCheckEligiiblityStatus");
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("GetGovernoratesAreas")]
        [HttpGet]
        public List<GovernoratesAreasResponse> GetGovernoratesAreas()
        {
            var param = new Dictionary<string, object>();

            var outParam = new Dictionary<string, object>();
            List<GovernoratesAreasResponse> returnParam = new List<GovernoratesAreasResponse>();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                ResponseResult ListResult = new ResponseResult();

                try
                {
                    using (UserIdentityOperation userIdentityOperation = new UserIdentityOperation())
                    {
                        returnParam = userIdentityOperation.GetGovernoratesAreas(out ListResult);

                        outParam.Add("ListResult", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UserIdentityGetGovernoratesAreas");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    ListResult = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    ListResult = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }

                catch (UnAuthorizedException e)
                {
                    ListResult = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (ListResult.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        #region API Validation MSG       
        [APIResponse(-7254, "You are not allowed to change the data for identity.")]
        [APIResponse(-7256, "Identity is not added.")]
        [APIResponse(-7261, "No area matched.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("SubmitAddress")]
        [HttpPost]
        public SubmitAddressResponse SubmitAddress(string GovernorateID, string AreaID, string Area, string Block, string Street, string Building, string Floor = "", string Direction = "")
        {
            var param = new Dictionary<string, object>();
            param.Add("GovernorateID ", GovernorateID);
            param.Add("AreaID", AreaID);
            param.Add("Area", Area);
            param.Add("Block", Block);
            param.Add("Street", Street);
            param.Add("Building", Building);
            param.Add("Floor", Floor);
            param.Add("Direction", Direction);

            var outParam = new Dictionary<string, object>();
            SubmitAddressResponse returnParam = new SubmitAddressResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (UserIdentityOperation userIdentityOperation = new UserIdentityOperation())
                    {
                        returnParam = userIdentityOperation.SubmitAddress(GovernorateID, AreaID, Area, Block, Street, Building, Floor, Direction);

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UserIdentitySubmitAddress");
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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

        [Route("UploadCustomerImage")]
        [HttpPost]
        public UploadCustomerImageResponse UploadCustomerImage(int ImageType, [FromBody] string ImageBase64)
        {
            var param = new Dictionary<string, object>();
            param.Add("ImageType", ImageType);
            param.Add("ImageBase64", ImageBase64);

            var outParam = new Dictionary<string, object>();
            UploadCustomerImageResponse returnParam = new UploadCustomerImageResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (UserIdentityOperation userIdentityOperation = new UserIdentityOperation())
                    {
                        returnParam = userIdentityOperation.UploadCustomerImageResponse(ImageType, ImageBase64);

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UserIdentityUploadCustomerImage");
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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
