using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.Integration;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.VideoVerification;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;


namespace LP.WSC.Micro.VideoVerification
{
    public class VideoVerification
    {
        /// <summary>
        /// Get Video Verification QueueID
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public GetVideoVerificationQueueIDResponse GetVideoVerificationQueueID(int regId, out int code)
        {
            CAS_ServicesIntegration CASService = new CAS_ServicesIntegration();
            string lang = "";
            string UserIP = "";
            Core.CASService.VideoVerificationResponse videoverificationresponse = new Core.CASService.VideoVerificationResponse();
            Core.CASService.VideoVerificationRequest videoverificationRequest = new Core.CASService.VideoVerificationRequest();
            using (WSCEntities db = new WSCEntities())
            {
                var userreg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive && x.CustomerID != null);

                if (!string.IsNullOrWhiteSpace(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Lang"]) &&!string.IsNullOrWhiteSpace( System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["UserIP"] ))
                {
                    lang = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Lang"];
                    UserIP = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["UserIP"];
                }
                else
                {
                    code = -1;
                    return new GetVideoVerificationQueueIDResponse();
                }
                if (userreg != null)
                {
                    LP.WSC.Core.CRMIntegration.ReadCustomerResponse CustomerData = new Core.CRMIntegration.ReadCustomerResponse();
                    CustomerData = LP.WSC.Core.CRMIntegration.CRMWrapper.ReadCustomer(new LP.WSC.Core.CRMIntegration.ReadCustomerRequest() { contactid = userreg.CustomerID ?? string.Empty });
                    if (CustomerData.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                    {
                        if (CustomerData.Data != null)
                        {
                            string ISO_3 = CustomerData.Data.nationality == null ? "abc" : CustomerData.Data.nationality;
                            var ISO_2 = db.Countries.FirstOrDefault(x => x.ISO_3 == ISO_3);
                            var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId &&(x.ReservationStatus == (int)ReservationType.initial|| x.ReservationStatus == (int)ReservationType.commit)&& x.BookingExpiryDate>DateTime.Now);
                            videoverificationRequest = new Core.CASService.VideoVerificationRequest
                            {
                                Lang = lang,
                                Address = CustomerData.Data.address == null ? "abc" : CustomerData.Data.address,
                                IPAddress = UserIP,
                                MSISDN = bookednumber?.BookedNumber == null ? string.Empty : bookednumber.BookedNumber,
                                CustomerID= CustomerData.Data.contactid,
                                NationalityISO2=ISO_2?.ISO_2

                            };
                            videoverificationresponse= CASService.GetVideoVerificationSession(videoverificationRequest);
                            
                            if (videoverificationresponse.Code == "0")
                            {
                                code = 0;
                                return new GetVideoVerificationQueueIDResponse { action_id = videoverificationresponse.ActionID, customer_name = CustomerData.Data.firstname + " " + CustomerData.Data.lastname, queue = videoverificationresponse.QueueID };
                            }
                            else
                            {
                                code = -2;
                                return new GetVideoVerificationQueueIDResponse();
                            }
                        }
                        else
                        {
                            code = -2;
                            return new GetVideoVerificationQueueIDResponse();
                        }
                    }
                    else
                    {
                        code = -2;
                        return new GetVideoVerificationQueueIDResponse();
                    }
                }
                else
                {
                    code = -2;
                    return new GetVideoVerificationQueueIDResponse();
                }

            }
        }
    }
}