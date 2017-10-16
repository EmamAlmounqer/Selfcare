
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.SubscribePreDefinedBundle;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using VMSA.Common.ErrorHandling;
using System.ServiceModel.Web;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.SubscribePreDefinedBundle
{
    public class SubscribePreDefined
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        /// <summary>
        /// Subscribe PreDefined Bundle
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ID"></param>
        /// <param name="regId"></param>
        /// <param name="email"></param>
        /// <param name="resultCode"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool SubscribePreDefinedBundle(string MSISDN, string ID, int regId, string email, out ResultCode resultCode, out int code)
        {
            decimal CrditCard = 0;
            decimal Balance = 0;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    resultCode = new ResultCode();
                    code = -2;
                    return false;
                }
                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == 1);

                if (usercrdit != null)
                {
                    using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                    {

                        resultCode = Client.SubscribeToPredefinedPlans(MSISDN, Convert.ToInt32(ID), int.Parse(DiscountIdfreebalance), usercrdit.CreditID, PlanServices.ePaymentMethod.CREDIT_CARD, string.Empty, email, PlanServices.eLanguage.English, out CrditCard, out Balance);
                        code = 0;
                        if (resultCode.ResultStatus == ResultCodeStatus.Success)
                            return true;
                        else
                            return false;
                    }
                }
                else
                {
                    resultCode = new ResultCode();
                    code = 5;//Saved credit card not found.
                    return false;
                }
            }
        }
        /// <summary>
        /// Save Selected PreDefined Bundle
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="RegID"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool SaveSelectedPreDefinedBundle(string ID, int RegID, out int code)
        {
            List<PlanServices.PredefinedPlan> PredefinedPlanService = null;
            bool Flag = false;
            bool DiscountFlag = false;
            string deviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            bool flag = false;

            using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
            {

                Client.GetAvailablePredefinedPlans(null, out PredefinedPlanService);
                foreach (var item in PredefinedPlanService)
                {
                    if (item.Id == Convert.ToInt16(ID))
                    {
                        Flag = true;
                        break;
                    }
                }
            }
            if (Flag)
            {
                using (WSCEntities db = new WSCEntities())
                {

                    if (RegID != 0)
                    {
                        var savePlan = db.UserSelectedPlan.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == RegID);
                        if (savePlan != null)
                        {
                            db.UserSelectedPlan.RemoveRange(db.UserSelectedPlan.Where(x => x.RegId == RegID).ToList());
                        }
                    }
                    else
                    {
                        var savePlan = db.UserSelectedPlan.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == 0);
                        if (savePlan != null)
                        {
                            db.UserSelectedPlan.RemoveRange(db.UserSelectedPlan.Where(x => x.DeviceId == deviceId).ToList());
                        }
                    }

                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        DiscountFlag = true;
                    }

                    if (RegID != 0)
                    {
                        UserSelectedBundle userOldPlan = db.UserSelectedBundle.FirstOrDefault(p => p.RegId == RegID.ToString());
                        if (userOldPlan != null)
                        {
                            userOldPlan.BundleID = ID;
                            userOldPlan.IsDiscounted = DiscountFlag;
                            userOldPlan.CreationDate = DateTime.Now.ToString();
                            if (!string.IsNullOrEmpty(deviceId))
                            {
                                userOldPlan.DeviceId = deviceId;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(deviceId))
                            {
                                UserSelectedBundle userOldPlanBydeviceId = db.UserSelectedBundle.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == "-1");
                                if (userOldPlanBydeviceId != null)
                                {
                                    userOldPlanBydeviceId.BundleID = ID;
                                    userOldPlanBydeviceId.IsDiscounted = DiscountFlag;
                                    userOldPlanBydeviceId.CreationDate = DateTime.Now.ToString();
                                    userOldPlanBydeviceId.RegId = RegID.ToString();
                                }
                                else
                                {
                                    UserSelectedBundle UserSelectedPlanobj = new UserSelectedBundle
                                    {
                                        CreationDate = DateTime.Now.ToString(),
                                        IsDiscounted = DiscountFlag,
                                        BundleID = ID,
                                        RegId = RegID.ToString(),

                                    };
                                    if (!string.IsNullOrEmpty(deviceId))
                                    {
                                        UserSelectedPlanobj.DeviceId = deviceId;
                                    }
                                    db.UserSelectedBundle.Add(UserSelectedPlanobj);
                                }

                            }
                            else
                            {
                                UserSelectedBundle UserSelectedPlanobj = new UserSelectedBundle
                                {
                                    CreationDate = DateTime.Now.ToString(),
                                    IsDiscounted = DiscountFlag,
                                    BundleID = ID,
                                    RegId = RegID.ToString(),

                                };
                                if (!string.IsNullOrEmpty(deviceId))
                                {
                                    UserSelectedPlanobj.DeviceId = deviceId;
                                }
                                db.UserSelectedBundle.Add(UserSelectedPlanobj);
                            }
                        }
                        db.SaveChanges();
                        code = 0;
                    }
                    else if (!string.IsNullOrEmpty(deviceId))
                    {
                        UserSelectedBundle userOldPlan = db.UserSelectedBundle.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == "-1");
                        if (userOldPlan != null)
                        {
                            userOldPlan.BundleID = ID;
                            userOldPlan.IsDiscounted = DiscountFlag;
                            userOldPlan.CreationDate = DateTime.Now.ToString();

                        }
                        else
                        {
                            UserSelectedBundle UserSelectedPlanobj = new UserSelectedBundle
                            {
                                CreationDate = DateTime.Now.ToString(),
                                IsDiscounted = DiscountFlag,
                                BundleID = ID,
                                RegId = "-1",
                                DeviceId = deviceId

                            };

                            db.UserSelectedBundle.Add(UserSelectedPlanobj);
                        }
                        db.SaveChanges();
                        code = 0;
                    }
                    else
                    {
                        code = 3;
                        return false;
                    }
                    string BookedNumber = string.Empty;
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                    if (number != null)
                    {
                        BookedNumber = number.BookedNumber;
                    }
                    HttpClientContext.Add("BookedNumber", BookedNumber);
                    if (code == 0 && number != null)
                    {
                        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = number.Registration.CustomerID, description = "", customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                    }
                    if (!string.IsNullOrEmpty(deviceId))
                        HttpClientContext.Add("uniqueDeviceId", deviceId);
                    if (ClientContext.Instance["Email"] != null)
                        param.Add(new @params { key = "email", value = ClientContext.Instance["Email"] });
                    for (int i = 0; i < 9; i++)
                    {
                        if (flag == false)
                        {
                            try
                            {
                                Url = deepLinkingGeneration.GetDeepLinking(string.Empty, "flow_status", param);
                                flag = true;
                            }
                            catch
                            {
                                flag = false;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    HttpClientContext.Add("DP_AddPaymentDetails_URL", Url);
                    return true;

                }

            }
            else
            {
                code = 002;
                return false;
            }

        }
    }   
}
