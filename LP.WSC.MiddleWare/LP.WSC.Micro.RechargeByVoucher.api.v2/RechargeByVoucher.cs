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

namespace LP.WSC.Micro.RechargeByVoucher.api.v2
{

    public class RechargeByVoucher
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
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
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == RegId);
                if (bookednumber == null)
                {
                    responseCode = 9;
                    return rechargeResponse;
                }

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
                responseCode = CreditManagementAPIs.GetVoucherDetails(voucherCode, out voucherDetails);
                if (responseCode == 0)
                {


                    responseCode = CreditManagementAPIs.voucherRefill(MSISDN, voucherCode, out voucherRefillDetails);
                    if (responseCode == 0)
                    {
                        if (voucherRefillDetails != null && !(voucherDetails.Number_series.Contains("GB") || voucherDetails.Voucher_type.StartsWith("Y")))
                        {
                            rechargeResponse = new RechargeByVoucherV2Response();
                            rechargeResponse.Plan = null;
                            rechargeResponse.Wallet = new WalletObj();
                            rechargeResponse.Wallet.refill_amount = (float)Math.Round(Convert.ToDouble(voucherRefillDetails.refilled_amount) / (1 + Convert.ToDouble(ConfigurationManager.AppSettings["VATPercent"])), 2);
                            rechargeResponse.Wallet.balance_currency = voucherRefillDetails.balance_currency;
                            rechargeResponse.Wallet.balance = (float)Convert.ToDouble(voucherRefillDetails.balance);
                            rechargeResponse.Wallet.vat = (float)Math.Round(Convert.ToDouble(voucherRefillDetails.refilled_amount)) - rechargeResponse.Wallet.refill_amount;//(float)Convert.ToDouble(rechargeResponse.RefillAmount * float.Parse(ConfigurationManager.AppSettings["VATPercent"]));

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
                                    rechargeResponse.Plan.Type = "DATA";//vocherService.Select(x => x.ChargingType.ToString()).FirstOrDefault();
                                    rechargeResponse.Plan.Value = vocherService.Select(x => x.InitialValue).FirstOrDefault();
                                    rechargeResponse.Plan.ValidityInDays = vocherService.Select(x => x.DurationInDays).FirstOrDefault();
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
                else
                {
                    responseCode = 9;
                    return rechargeResponse;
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
    }
}