
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using Microsoft.ServiceBus.Messaging;
using System;
using System.Configuration;
using System.Linq;
using System.ServiceModel;


namespace LP.WSC.Micro.CallBackService
{
    public class CallBackService
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private int MessageTime = Convert.ToInt32(ConfigurationManager.AppSettings.Get("MessageTime"));
        /// <summary>
        /// call back form ESB Termination Account
        /// </summary>
        /// <param name="email"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool TerminationAccount(string email, out int responseCode)
        {
            var incomingProperties = OperationContext.Current.IncomingMessageProperties;
            BrokeredMessageProperty incomingproperty = (BrokeredMessageProperty)incomingProperties[BrokeredMessageProperty.Name];
            try
            {
                //if (incomingproperty.DeliveryCount != 1)
                //{
                //    if (incomingproperty.DeliveryCount % MessageTime != 0)
                //    {
                //        responseCode = -4;
                //        return false;
                //    }
                //}
                LP.WSC.Core.Integration.CAS_ServicesIntegration CAS_ServicesIntegrationobj = new Core.Integration.CAS_ServicesIntegration();
                Core.CASService.BusinessBaseResponse NumberChangeResult = null;
                using (WSCEntities db = new WSCEntities())
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                    if (registration != null)
                    {

                        if (registration.IsTerminationScheduled == true)
                        {
                            var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                            UserCreditCard usercreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == registration.ID && x.IsActive && x.PaymentType == 1);
                            if (bookednumber != null)
                            {
                                NumberChangeResult = CAS_ServicesIntegrationobj.TerminateCustomer(bookednumber.BookedNumber);
                                if (NumberChangeResult.Code == "0")
                                {
                                    registration.IsActive = false;
                                    registration.TerminationDate = DateTime.Now;
                                    registration.AccountStatus = (int)AccountStatus.Terminated;
                                    if (usercreditcard != null)
                                        usercreditcard.IsActive = false;
                                    db.SaveChanges();
                                    incomingproperty.Message.Complete();
                                    CommonSession.ClearAllDbSessionsESB(db, registration.Email);
                                    CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
                                    responseCode = 0;
                                    return true;
                                }
                                else
                                {
                                    responseCode = -4;
                                    return false;
                                }
                            }
                            else
                            {
                                registration.IsActive = false;
                                registration.TerminationDate = DateTime.Now;
                                registration.AccountStatus = (int)AccountStatus.Terminated;
                                if (usercreditcard != null)
                                    usercreditcard.IsActive = false;
                                db.SaveChanges();
                                incomingproperty.Message.Complete();
                                CommonSession.ClearAllDbSessionsESB(db, registration.Email);
                                CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
                                responseCode = 0;
                                return true;
                            }
                        }
                        else
                        {
                            responseCode = 0;
                            incomingproperty.Message.Complete();
                            return true;
                        }
                    }
                    else
                    {
                        responseCode = -1;
                        incomingproperty.Message.Complete();
                        return true;

                    }
                }


            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService", "email:" + email, ex);
                responseCode = 0;
                incomingproperty.Message.Complete();
                return true;
            }
        }
    }
}
