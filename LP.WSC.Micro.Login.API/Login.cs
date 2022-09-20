using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Login;
using LP.WSC.NobillCommunicator;
using System.Configuration;


namespace LP.WSC.Micro.Login.API
{
    public class Login
    {
        private string UnRegistrPassword = ConfigurationManager.AppSettings["UnRegistrPassword"];
       
        

        public booleanResult UnRegistr(string Email, string Password)
        {
            booleanResult booleanResultobj = new booleanResult();
            if ((!string.IsNullOrWhiteSpace(Password) || !string.IsNullOrEmpty(Password)) && Password.Trim() == UnRegistrPassword)
            {
                if (!string.IsNullOrEmpty(Email) || !string.IsNullOrWhiteSpace(Email))
                {
                    using (WSCEntities db = new WSCEntities())
                    {
                        var UserRegistr = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                        if (UserRegistr != null)
                        {
                            using (var dbContextTransaction = db.Database.BeginTransaction())
                            {
                                try
                                {
                                    db.DeliveryRequestTracking.RemoveRange(db.DeliveryRequestTracking.Where(x => x.DeliveryRequest.RegID == UserRegistr.ID).ToList());
                                    db.DeliveryRequest.RemoveRange(db.DeliveryRequest.Where(x => x.RegID == UserRegistr.ID).ToList());
                                    int responseCode = 0;
                                    foreach (Booked_Numbers item in db.Booked_Numbers.Where(x => x.RegId == UserRegistr.ID))
                                    {

                                        if (item.ReservationStatus == (int)ReservationType.MNPInitial)
                                        {
                                            item.ReservationStatus = (int)ReservationType.cancel;
                                            item.CancelReservationTime = DateTime.Now;
                                        }
                                        else
                                        {
                                            responseCode = NumberBookingAPIs.UnReserveNumber(item.BookedNumber);

                                            if (responseCode == 0)
                                            {
                                                try
                                                {
                                                    item.ReservationStatus = (int)ReservationType.cancel;
                                                    item.CancelReservationTime = DateTime.Now;
                                                }
                                                catch (Exception ex)
                                                {
                                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                                }

                                            }
                                        }
                                        db.SaveChanges();
                                    }
                                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == UserRegistr.ID);

                                    db.MNPStaging.RemoveRange(db.MNPStaging.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    //db.LostSIMsLogs.RemoveRange(db.LostSIMsLogs.Where(x => x.Booked_Numbers.RegId == UserRegistr.ID).ToList());

                                    db.Booked_Numbers.RemoveRange(db.Booked_Numbers.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    db.Recurrent.RemoveRange(db.Recurrent.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    db.UserNotificationPermissions.RemoveRange(db.UserNotificationPermissions.Where(x => x.RegID == UserRegistr.ID).ToList());

                                    db.RegistrationStatus.RemoveRange(db.RegistrationStatus.Where(x => x.RegID == UserRegistr.ID).ToList());

                                    db.RegistrationLoginProviderDetails.RemoveRange(db.RegistrationLoginProviderDetails.Where(x => x.RegistrationLoginProvider.RegId == UserRegistr.ID).ToList());

                                    db.RegistrationLoginProvider.RemoveRange(db.RegistrationLoginProvider.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    db.RegistrationUserProfile.RemoveRange(db.RegistrationUserProfile.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    db.Verification.RemoveRange(db.Verification.Where(x => x.RegID == UserRegistr.ID).ToList());

                                    db.DeviceRegistration.RemoveRange(db.DeviceRegistration.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    var userdevice = db.UserDevices.Where(x => x.RegID == UserRegistr.ID).ToList();
                                    foreach (UserDevices item in userdevice)
                                    {
                                        item.RegID = null;
                                    }

                                    db.UserCreditCard.RemoveRange(db.UserCreditCard.Where(c => c.RegID == UserRegistr.ID).ToList());

                                    db.ChangeNumberLog.RemoveRange(db.ChangeNumberLog.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    db.SocialQueueHistory.RemoveRange(db.SocialQueueHistory.Where(x => x.RegID == UserRegistr.ID).ToList());

                                    db.UpdateEmailRequest.RemoveRange(db.UpdateEmailRequest.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    db.MNPChangeNumberLog.RemoveRange(db.MNPChangeNumberLog.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    db.UserSignature.RemoveRange(db.UserSignature.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    db.UserSelectedBundle.RemoveRange(db.UserSelectedBundle.Where(x => x.RegId == UserRegistr.ID.ToString()).ToList());

                                    db.UserSelectedPlan.RemoveRange(db.UserSelectedPlan.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    db.BoostersHistory.RemoveRange(db.BoostersHistory.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    var Thresholdobj = db.Threshold.FirstOrDefault(x => x.RegId == UserRegistr.ID);
                                    if (Thresholdobj != null)
                                    {
                                        db.ThresholdTransaction.RemoveRange(db.ThresholdTransaction.Where(x => x.ThresholdId == Thresholdobj.Id).ToList());
                                    }
                                    db.Threshold.RemoveRange(db.Threshold.Where(x => x.RegId == UserRegistr.ID).ToList());

                                    CRMWrapper.DeleteCustomer(new DeleteCustomerRequest { contactid = UserRegistr.CustomerID });

                                    db.Registration.RemoveRange(db.Registration.Where(x => x.ID == UserRegistr.ID).ToList());

                                    CommonSession.ClearSessionsDBExceptSessionID(Email, string.Empty);
                                    dbContextTransaction.Commit();
                                    if (!CommonUtilites.UpdateNotification(UserRegistr.ID, "", "UnRegister"))
                                    {

                                    }
                                    db.SaveChanges();

                                    booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return booleanResultobj;
                                }
                                catch (Exception ex)
                                {
                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                    dbContextTransaction.Rollback();
                                    booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                    return booleanResultobj;
                                }
                            }
                        }
                        else
                        {
                            booleanResultobj.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                            return booleanResultobj;
                        }
                    }
                }
                else
                {
                    booleanResultobj.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                    return booleanResultobj;
                }
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidUsernameOrPasswords].Result;
                booleanResultobj.Response.ErrorMessage = "Invalid Password";
                return booleanResultobj;
            }
        }
    }
}
