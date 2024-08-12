using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.RechargeByVoucher;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.POPlanServices;
using RestSharp;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContract.GetUserProfile;

namespace LP.WSC.Micro.RechargeByVoucher.api.v2
{

    public class RechargeByVoucher
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private bool IsKSA = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsKSA"] ?? "false");
        /// <summary>
        /// Recharge Voucher in the wallet
        /// </summary>
        /// <param name="voucherCode"> 12 digit ex :"123456789123" </param>
        /// <param name="MSISDN">971585003220</param>
        /// <param name="RegId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public RechargeByVoucherV2Response RechargeVoucher(string voucherCode, string MSISDN, int RegId, out int responseCode)
        {
            ResultCode resultCode = new ResultCode();
            RechargeByVoucherV2Response rechargeResponse = new RechargeByVoucherV2Response();
            LP.WSC.NobillCommunicator.VMNobillAPIs.VoucherRefill voucherRefillDetails = null;
            LP.WSC.NobillCommunicator.VMNobillAPIs.Voucher voucherDetails = null;
            SubscribtionData subscribtionDetails = null;
            using (WSCEntities db = new WSCEntities())
            {
                if (!string.IsNullOrEmpty(voucherCode))
                    voucherCode = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(voucherCode);

                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == RegId);
                if (bookednumber == null)
                {
                    responseCode = 9;
                    return rechargeResponse;
                }
                ModifyCustomerStatus(MSISDN);
                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                if (NumberDetails == 0)
                {
                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked || subscribtionDetails.status == status.activeForzen)
                    {
                        responseCode = 8;
                        return rechargeResponse;
                    }
                }
                else
                {
                    responseCode = 7;
                    return rechargeResponse;
                }

                if (IsKSA)
                {
                    //--------------Check Digital Offer----------------------------------------------
                    IRestResponse response = null;
                    RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseGetUserProfileURL"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["IsDigitalOfferApiURL"], Method.GET);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);

                    response = client1.Execute(request);

                    var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                    var DigitalOffersummaryResponse = JsonConvert.DeserializeObject<IsDigitalOfferResponse>(response.Content);
                    if (DigitalOffersummaryResponse?.IsDigitalOffer ?? false)
                    {
                        responseCode = 11;
                        return rechargeResponse;
                    }
                    //-------------------------------------------------------------------------------
                }
                responseCode = CreditManagementAPIs.GetVoucherDetails(voucherCode, out voucherDetails);
                responseCode = CreditManagementAPIs.voucherRefill(MSISDN, voucherCode, out voucherRefillDetails);
                if (responseCode == 0)
                {
                    if (voucherRefillDetails != null && !(voucherDetails.Number_series.Contains("GB") || voucherDetails.Voucher_type.StartsWith("Y")))
                    {
                        rechargeResponse = new RechargeByVoucherV2Response();
                        rechargeResponse.Plan = null;
                        rechargeResponse.Wallet = new WalletObj();
                        rechargeResponse.Wallet.RefillAmount = (float)Math.Round(Convert.ToDouble(voucherRefillDetails.refilled_amount) / (1 + Convert.ToDouble(ConfigurationManager.AppSettings["VATPercent"])), 2);
                        rechargeResponse.Wallet.BalanceCurrency = voucherRefillDetails.balance_currency;
                        rechargeResponse.Wallet.Balance = (float)Convert.ToDouble(voucherRefillDetails.balance);
                        rechargeResponse.Wallet.VAT = (float)Math.Round(Convert.ToDouble(voucherRefillDetails.refilled_amount)) - rechargeResponse.Wallet.RefillAmount;//(float)Convert.ToDouble(rechargeResponse.RefillAmount * float.Parse(ConfigurationManager.AppSettings["VATPercent"]));

                        HttpClientContext.Add("Amount", voucherRefillDetails.refilled_amount);
                        HttpClientContext.Add("ResponseCode", "Voucher");
                    }
                    else
                    {
                        using (POPlanServices client = new POPlanServices())
                        {
                            var vocherService = client.GetServices(new ServiceRequest() { Filters = new Dictionary<string, string>() { { "VoucherType", voucherDetails.Voucher_type } } }, out resultCode);
                            if (vocherService != null)
                            {
                                rechargeResponse = new RechargeByVoucherV2Response();
                                rechargeResponse.Plan = new PlanObj();
                                rechargeResponse.Plan.ExpiryDate = null;
                                rechargeResponse.Plan.Type = vocherService.Select(x => x.ChargingType.ToString()).FirstOrDefault();
                                rechargeResponse.Plan.Value = vocherService.Select(x => x.InitialValue).FirstOrDefault();
                                rechargeResponse.Plan.Unit = UnitMaping(vocherService.Select(x => x.Unit).FirstOrDefault());
                                rechargeResponse.Wallet = null;
                            }
                            else
                            {
                                rechargeResponse = new RechargeByVoucherV2Response();
                                rechargeResponse.Plan = new PlanObj();
                                rechargeResponse.Wallet = null;
                            }

                        }

                    }
                }
            }
            return rechargeResponse;
        }

        private string UnitMaping(eMeasurementUnit unit)
        {
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }

        public bool ModifyCustomerStatus(string MSISDN)
        {
            #region Check nobill status
            IRestResponse response = null;
            RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseModifyStatusURL"]);
            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ModifyStatusApiURL"], Method.POST);
            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
            request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);
            response = client1.Execute(request);
            var responseResult = new { ErrorCode = "", ErrorMessage = "" };
            dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());
            if (!response.IsSuccessful)
            {
                return false;
            }
            return true;
            #endregion
        }

    }
}