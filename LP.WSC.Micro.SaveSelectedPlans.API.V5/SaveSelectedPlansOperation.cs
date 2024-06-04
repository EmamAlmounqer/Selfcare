using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using System.Configuration;
using RestSharp;
using LP.WSC.Micro.DataContract.Extras;
using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using booleanResult = LP.WSC.Micro.DataContract.SaveSelectedPlansV3.booleanResult;

namespace LP.WSC.Micro.SaveSelectedPlans.API.V5
{
    public class SaveSelectedPlansOperation : OperationBase
    {
        private static string _summaryAPIURL = ConfigurationManager.AppSettings["SummaryAPIURL"];
        public SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode,bool Is5G)
        {
            SaveSelectedPlanResponse Response = new SaveSelectedPlanResponse();

            string Email = null;
            int RegID = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }


            SaveSelectedPlans SaveSelectedPlansObj = new SaveSelectedPlans();
            int responseCode = -1;
            Response = SaveSelectedPlansObj.SaveUserSelectedPlans(RegID, selectedSubscriptionTypeIDs, PromotionCodes, productCode, Is5G, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else if (responseCode == 1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidselectedSubscriptionTypeIDsFormat].Result;
                return Response;
            }
            if (responseCode == 2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                return Response;
            }
            if (responseCode == 3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Response;
            }
            if (responseCode == 4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                return Response;
            }
            if (responseCode == 5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidNumberOfPlans].Result;
                return Response;
            }
            if (responseCode == 6)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThisUserPayingAndSavedAPlanFromBefore].Result;
                return Response;
            }
            if (responseCode == 7)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheNumberVanityNotSameVanityPlan].Result;
                return Response;
            }
            if (responseCode == 8)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThePromoIsNotApplicableWithSocialPlan].Result;
                return Response;
            }
            if (responseCode == 9)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (responseCode == 10)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheSelectedplannotAvailableUnderTheSelectedProduct].Result;
                return Response;
            }
            if (responseCode == 11)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NoAvailable5Gnumbers].Result;
                return Response;
            }
            if (responseCode == 12)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CustomerIDNotEligibleforPostpaidplan].Result;
                return Response;
            }
            else
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Response;
        }

        public booleanResult ClearPlanSelection()
        {
            booleanResult response = new booleanResult();

            int RegId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            using (WSCEntities db = new WSCEntities())
            {
                var selectedPlan = db.UserSelectedPlan.Where(x => x.RegId == RegId).FirstOrDefault();
                if (selectedPlan != null && selectedPlan.ServicePaymentId == null)
                {
                    db.UserSelectedPlan.Remove(selectedPlan);
                    db.SaveChanges();

                    response.Response = new ValidationMsg()[ResponseCode.Success].Result;
                    return response;
                }
                else if (selectedPlan != null && selectedPlan.ServicePaymentId != null)
                {
                    // check the payment status
                    var payment = selectedPlan.ServicePayment;
                    if (!payment.IsServiceDelivered && !payment.IsConfirmed.Value)
                    {
                        db.UserSelectedPlan.Remove(selectedPlan);
                        db.SaveChanges();

                        response.Response = new ValidationMsg()[ResponseCode.Success].Result;
                        return response;
                    }
                    else
                    {
                        response.Response = new ValidationMsg()[ResponseCode.CannotDoThisAction].Result;
                        return response;
                    }
                }
                else
                {
                    response.Response = new ValidationMsg()[ResponseCode.CannotDoThisAction].Result;
                    return response;
                }
            }
        }
    }
}