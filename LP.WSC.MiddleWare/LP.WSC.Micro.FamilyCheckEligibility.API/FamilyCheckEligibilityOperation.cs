using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.FamilyCheckEligibility;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System.Configuration;


namespace LP.WSC.Micro.FamilyCheckEligibility.API
{
    public class FamilyCheckEligibilityOperation : OperationBase
    {
        string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"].ToString();

        public FamilyCheckEligibilityResponse FamilyCheckEligibility(string msisdn)
        {
            FamilyCheckEligibilityResponse familyCheckEligibilityResponse = new FamilyCheckEligibilityResponse();

            if (!msisdn.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + msisdn;
            }

            SubscribtionData subscribtionDetails = null;
            int result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);

            if (subscribtionDetails != null)
            {
                string accountNumber = subscribtionDetails.account_number;

                // GetCustomerDetails(accountNumber)

                if (true) //customerDetailsResponse != null
                {
                    //Api that returns idNumber, idType, nationalityID and cityID

                    if (true) //apiResponse != null
                    {
                        string idNumber = string.Empty;  //Set IDNumber
                        string idType = string.Empty;  //Set IDType
                        string nationalityID = string.Empty; //Set NationalityID

                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                        {
                            var eligibilityServiceRequest = new ActivationService.EligibilityServiceRequest
                            {
                                IDNumber = idNumber,
                                IDType = idType,
                                NationalityCode = nationalityID,
                                SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid
                            };

                            var checkEligibility = client.CheckEligibilityService(eligibilityServiceRequest);

                            familyCheckEligibilityResponse.IsEligible = checkEligibility.IsEligible;
                            familyCheckEligibilityResponse.Response.Code = int.Parse(checkEligibility.ResponseCode);
                            familyCheckEligibilityResponse.Response.IsSuccess = true;
                        }

                    }
                }
            }

            familyCheckEligibilityResponse.Response.Code = -8;
            familyCheckEligibilityResponse.Response.IsSuccess = false;

            return familyCheckEligibilityResponse;
        }
    }
}