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

namespace LP.WSC.Micro.RechargeByVoucher.API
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
        public RechargeByVoucherResponse RechargeVoucher(string voucherCode, string MSISDN, int RegId, out int responseCode)
        {
            RechargeByVoucherResponse rechargeResponse = new RechargeByVoucherResponse();
            LP.WSC.NobillCommunicator.VMNobillAPIs.VoucherRefill voucherRefillDetails = null;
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

                responseCode = CreditManagementAPIs.voucherRefill(MSISDN, voucherCode, out voucherRefillDetails);
                if (responseCode == 0)
                {
                    if (voucherRefillDetails != null)
                    {
                        rechargeResponse = new RechargeByVoucherResponse();
                        rechargeResponse.RefillAmount = (float)Math.Round(Convert.ToDouble(voucherRefillDetails.refilled_amount) / (1 + Convert.ToDouble(ConfigurationManager.AppSettings["VATPercent"])), 2);
                        rechargeResponse.BalanceCurrency = voucherRefillDetails.balance_currency;
                        rechargeResponse.Balance = (float)Convert.ToDouble(voucherRefillDetails.balance);
                        rechargeResponse.VAT = (float)Convert.ToDouble(rechargeResponse.RefillAmount * float.Parse(ConfigurationManager.AppSettings["VATPercent"]));//(float)Math.Round(Convert.ToDouble(voucherRefillDetails.refilled_amount)) - rechargeResponse.RefillAmount;//(float)Convert.ToDouble(rechargeResponse.RefillAmount * float.Parse(ConfigurationManager.AppSettings["VATPercent"]));
                        HttpClientContext.Add("Amount", voucherRefillDetails.refilled_amount);
                        HttpClientContext.Add("ResponseCode", "Voucher");
                    }
                }
            }
            return rechargeResponse;
        }


        public static List<int> StringToAscii(string voucherCode)
        {
            if (string.IsNullOrEmpty(voucherCode))
                throw new ArgumentException("Value cannot be null or empty.", nameof(voucherCode));

            return voucherCode.Select(System.Convert.ToInt32).ToList();
        }
    }
}