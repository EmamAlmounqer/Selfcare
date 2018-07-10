using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Product;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.Product
{
    public class SCProduct : ISCProduct, IProduct
    {

        public GetProductResponse GetProduct(int ProductId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ProductId", ProductId } };

            GetProductResponse returnParam = new GetProductResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ProductOperation opration = new ProductOperation())
                    {
                        returnParam = opration.GetProduct(ProductId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetProduct");
                        return returnParam;
                    }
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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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

        public GetProductListResponse GetProductList()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };

            GetProductListResponse returnParam = new GetProductListResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ProductOperation opration = new ProductOperation())
                    {
                        returnParam = opration.GetProductList();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetProductList");
                        return returnParam;
                    }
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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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

        public GetProductListResponse SelectProduct(Dictionary<string, string> customerDetails)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "customerDetails", customerDetails } };

            GetProductListResponse returnParam = new GetProductListResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ProductOperation opration = new ProductOperation())
                    {
                        returnParam = opration.SelectProduct(customerDetails);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SelectProduct");
                        return returnParam;
                    }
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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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


        public GetProductResponse SelectAndSaveProduct(Dictionary<string, string> customerDetails)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "customerDetails", customerDetails } };

            GetProductResponse returnParam = new GetProductResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ProductOperation opration = new ProductOperation())
                    {
                        returnParam = opration.SelectAndSaveProduct(customerDetails);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SelectAndSaveProduct");
                        return returnParam;
                    }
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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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

        public ProductsByCategorynResponse GetProductsByAttribute(string productAttribute)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "productCategory", productAttribute } };

            ProductsByCategorynResponse returnParam = new ProductsByCategorynResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ProductOperation opration = new ProductOperation())
                    {
                        returnParam = opration.GetProductsByCategory(productAttribute);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetProductsByCategory");
                        return returnParam;
                    }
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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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