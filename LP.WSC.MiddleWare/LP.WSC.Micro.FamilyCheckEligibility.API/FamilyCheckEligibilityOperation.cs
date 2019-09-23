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
            try
            {
                    if (!msisdn.StartsWith(COUNTRY_CODE))
                    {
                        msisdn = COUNTRY_CODE + msisdn;
                    }

                    SubscribtionData subscribtionDetails = null;
                    int result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);

                    if (result == 0)
                    {
                        string accountNumber = subscribtionDetails.account_number;

                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                        {
                            try
                            {
                                var checkEligibilityServiceRequest = new ActivationService.CheckEligibilityServiceByMSISDNRequest
                                {
                                    MSISDN = msisdn,
                                    NobillAccountNumber = accountNumber,
                                    SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid
                                };
                                var isEligible = client.CheckEligibilityServiceByMSISDN(checkEligibilityServiceRequest).IsEligible;

                                    familyCheckEligibilityResponse.IsEligible = isEligible;
                                    familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return familyCheckEligibilityResponse;
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                                familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                return familyCheckEligibilityResponse;
                            }
                        }
                    }

                    familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return familyCheckEligibilityResponse;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return familyCheckEligibilityResponse;
            }
        }

    }
}