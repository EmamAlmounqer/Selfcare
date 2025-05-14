using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.RechargeByVoucher;

namespace LP.WSC.Micro.RechargeByVoucher.api.v2
{
    public class RechargeByVoucherOperation : OperationBase
    {
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        public RechargeByVoucherV2Response RechargeByVoucher(string voucherCode, string MSISDN)
        {
            RechargeByVoucherV2Response Response = new RechargeByVoucherV2Response();
            string Email = string.Empty;
            int regid;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regid = Convert.ToInt32(ClientContext.Instance["RegId"]);

            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

            List<string> strList = WhiteListNumber.Split(',').ToList();
            if (strList != null)
            {
                string items = strList.Find(item => item == MSISDN);
                if (items == null)
                {
                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                    {
                        MSISDN = TestPhoneNumber;
                    }
                }
            }


            RechargeByVoucher RechargeByVoucherObj = new RechargeByVoucher();
            int responseCode = -1;
            Response = RechargeByVoucherObj.RechargeVoucher(voucherCode, MSISDN, regid, out responseCode);
            if (Response != null && responseCode == 0)
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == 4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VoucherHasAlreadyBeenUsedOrNotFound].Result;
            }
            else if (responseCode == 3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.RefillNotAllowed].Result;
            }

            else if (responseCode == 7)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
            }
            else if (responseCode == 8)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
            }
            else if (responseCode == 11)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.RechargeByVoucherIsNotAllowedForDigitalOffers].Result;
            }
            else if (responseCode == 9)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VoucherStatusIsNotValid].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }
    }
}