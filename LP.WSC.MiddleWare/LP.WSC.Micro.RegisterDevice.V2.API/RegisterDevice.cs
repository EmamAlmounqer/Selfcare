using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.Remoting.Messaging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.RegisterDevice;
using System.Configuration;
using LP.WSC.Core.NotificationIntegration;
using System.Threading.Tasks;

namespace LP.WSC.Micro.RegisterDevice.V2.API
{
    public class RegisterDevice
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        /// <summary>
        /// Device registration details(Token,DeviceID,ChannelID"IOS,Android")
        /// </summary>
        /// <param name="Token"></param>
        /// <param name="DeviceID"></param>
        /// <returns></returns>
        public bool DeviceRegistration(string Token, string DeviceID, DeviceDetails DeviceDetails)
        {
            string ChannelID = "";
            if ((string)HttpClientContext.Get("ChannelID")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]*/ != null)
            {
                ChannelID = (string)HttpClientContext.Get("ChannelID")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]*/;
            }
            using (WSCEntities db = new WSCEntities())
            {
                UserDevices userDevices = db.UserDevices.FirstOrDefault(p => p.ID == DeviceID && p.ChannelID == ChannelID);
                if (userDevices != null && !string.IsNullOrEmpty(Token))
                {
                    userDevices.IsActive = true;
                    userDevices.Token = Token;
                    userDevices.ChannelID = ChannelID;
                    userDevices.CreationDate = DateTime.Now;
                    int? regId = null;
                    if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                    {
                        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        userDevices.RegID = regId;
                    }
                    db.SaveChanges();
                    return UpdateCustomerPreferences(Token, DeviceID, ChannelID);
                }
                else if (userDevices == null && !string.IsNullOrEmpty(Token))
                {
                    int? regId = null;
                    if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    userDevices = new UserDevices { IsActive = true, Token = Token, ID = DeviceID, RegID = regId, ChannelID = ChannelID, CreationDate = DateTime.Now };
                    db.UserDevices.Add(userDevices);
                    db.SaveChanges();
                    if (DeviceDetails != null)
                    {
                        if (DeviceDetails.adid != null && DeviceDetails.adid != string.Empty)
                        {
                            DeviceProperty deviceDetail = new DeviceProperty();
                            deviceDetail.Key = "adid";
                            deviceDetail.Value = DeviceDetails.adid;
                            deviceDetail.DeviceId = userDevices.ID;
                            db.DeviceProperty.Add(deviceDetail);
                        }
                        if (DeviceDetails.android_id != null && DeviceDetails.android_id != string.Empty)
                        {
                            DeviceProperty deviseDetail = new DeviceProperty();
                            deviseDetail.Key = "android_id";
                            deviseDetail.Value = DeviceDetails.android_id;
                            deviseDetail.DeviceId = userDevices.ID;
                            db.DeviceProperty.Add(deviseDetail);
                        }

                        if (DeviceDetails.IDFA != null && DeviceDetails.IDFA != string.Empty)
                        {
                            DeviceProperty deviseDetail = new DeviceProperty();
                            deviseDetail.Key = "IDFA";
                            deviseDetail.Value = DeviceDetails.IDFA;
                            deviseDetail.DeviceId = userDevices.ID;
                            db.DeviceProperty.Add(deviseDetail);
                        }

                        if (DeviceDetails.IDFV != null && DeviceDetails.IDFV != string.Empty)
                        {
                            DeviceProperty deviseDetail = new DeviceProperty();
                            deviseDetail.Key = "IDFV";
                            deviseDetail.Value = DeviceDetails.IDFV;
                            deviseDetail.DeviceId = userDevices.ID;
                            db.DeviceProperty.Add(deviseDetail);
                        }

                        if (DeviceDetails.gps_adid != null && DeviceDetails.gps_adid != string.Empty)
                        {
                            DeviceProperty deviseDetail = new DeviceProperty();
                            deviseDetail.Key = "gps_adid";
                            deviseDetail.Value = DeviceDetails.gps_adid;
                            deviseDetail.DeviceId = userDevices.ID;
                            db.DeviceProperty.Add(deviseDetail);
                        }
                    }

                    db.SaveChanges();

                    return UpdateCustomerPreferences(Token, DeviceID, ChannelID);
                }
                else
                {
                    return false;
                }
            }
        }
        /// <summary>
        /// Revoke Push Notification Permission (delete Device)
        /// </summary>
        /// <param name="Token"></param>
        /// <returns></returns>
        public bool RevokePushNotificationPermission(string Token)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var userdevice = db.UserDevices.FirstOrDefault(x => x.Token == Token && x.IsActive);
                if (userdevice != null)
                {
                    userdevice.IsActive = false;
                    db.SaveChanges();
                    return true;
                }
                return true;
            }

        }
        /// <summary>
        /// Get Customer Reference And Notification
        /// </summary>
        /// <param name="param"></param>
        /// <param name="ID"></param>
        /// <param name="resultcode"></param>
        /// <returns></returns>
        public UserDevice GetCustomerReferenceAndNotification(string param, int ID, out int resultcode)
        {
            UserDevice returnParam = new UserDevice();
            UserDevices userdevice;
            Registration user;
            int code = 0;
            returnParam.ChannelPermissions = new List<Channel>();
            Booked_Numbers Booked;

            using (WSCEntities db = new WSCEntities())
            {

                switch (ID)
                {
                    case (int)ParamID.DeviceID:
                        userdevice = db.UserDevices.FirstOrDefault(x => x.ID == param && x.IsActive);
                        if (userdevice != null)
                        {
                            Booked = db.Booked_Numbers.FirstOrDefault(x => x.RegId == userdevice.RegID && x.ReservationStatus == 3 && x.BookingStatus == 1);
                            if (Booked == null) returnParam.MSISDN = "";
                            else returnParam.MSISDN = Booked.BookedNumber;
                            returnParam.DeviceID = userdevice.ID;
                            returnParam.Token = userdevice.Token;
                            returnParam.ChannelID = userdevice.ChannelID;
                            if (userdevice.Registration != null)
                            {
                                returnParam.Email = userdevice.Registration.Email;
                                returnParam.ChannelPermissions = ChannelPermissions((int)userdevice.RegID);
                            }
                            code = 0;
                            returnParam.Response.IsSuccess = true;
                        }
                        else
                        {
                            code = -1;
                            returnParam.Response.IsSuccess = false;
                            returnParam.DeviceID = param;

                        }
                        break;
                    case (int)ParamID.Token:
                        userdevice = db.UserDevices.FirstOrDefault(x => x.Token == param && x.IsActive);
                        if (userdevice != null)
                        {
                            Booked = db.Booked_Numbers.FirstOrDefault(x => x.RegId == userdevice.RegID && x.ReservationStatus == 3 && x.BookingStatus == 1);
                            if (Booked == null) returnParam.MSISDN = "";
                            else returnParam.MSISDN = Booked.BookedNumber;
                            returnParam.DeviceID = userdevice.ID;
                            returnParam.Token = userdevice.Token;
                            returnParam.ChannelID = userdevice.ChannelID;
                            if (userdevice.Registration != null)
                            {
                                returnParam.Email = userdevice.Registration.Email;
                                returnParam.ChannelPermissions = ChannelPermissions((int)userdevice.RegID);
                            }
                            code = 0;
                            returnParam.Response.IsSuccess = true;
                        }
                        else
                        {
                            code = 0;
                            returnParam.Response.IsSuccess = false;
                            returnParam.Token = param;

                        }
                        break;
                    case (int)ParamID.Email:
                        user = db.Registration.FirstOrDefault(x => x.Email == param && x.IsActive);
                        if (user != null)
                        {
                            userdevice = db.UserDevices.FirstOrDefault(x => (x.RegID == user.ID && x.IsActive) || (x.ID == user.DeviceId && x.IsActive));
                            if (userdevice != null)
                            {
                                Booked = db.Booked_Numbers.FirstOrDefault(x => x.RegId == userdevice.RegID && x.ReservationStatus == 3 && x.BookingStatus == 1);
                                if (Booked == null) returnParam.MSISDN = "";
                                else returnParam.MSISDN = Booked.BookedNumber;
                                returnParam.DeviceID = userdevice.ID;
                                returnParam.Token = userdevice.Token;
                                returnParam.Email = userdevice.Registration.Email;
                                returnParam.ChannelID = userdevice.ChannelID;
                                returnParam.ChannelPermissions = ChannelPermissions((int)userdevice.RegID);
                                code = 0;
                                returnParam.Response.IsSuccess = true;
                            }
                            else
                            {
                                code = 0;
                                returnParam.Response.IsSuccess = true;
                                returnParam.ChannelPermissions = ChannelPermissions(user.ID);
                                returnParam.Email = param;
                                returnParam.ChannelID = user.ChannelID;

                            }
                        }
                        else
                        {
                            code = 0;
                            returnParam.Response.IsSuccess = false;
                            returnParam.Email = param;

                        }
                        break;
                    case (int)ParamID.MSISDN:
                        param = param.StartsWith(COUNTRY_CODE) ? param : COUNTRY_CODE + param;
                        Booked = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == param && x.ReservationStatus == 3 && x.BookingStatus == 1);
                        if (Booked != null)
                        {

                            userdevice = db.UserDevices.FirstOrDefault(x => x.RegID == Booked.RegId && x.IsActive || (x.ID == Booked.Registration.DeviceId && x.IsActive));
                            if (userdevice != null)
                            {
                                returnParam.DeviceID = userdevice.ID;
                                returnParam.Token = userdevice.Token;
                                returnParam.MSISDN = Booked.BookedNumber;
                                returnParam.Email = userdevice.Registration.Email;
                                returnParam.ChannelID = userdevice.ChannelID;
                                returnParam.ChannelPermissions = ChannelPermissions((int)userdevice.RegID);
                                code = 0;
                                returnParam.Response.IsSuccess = true;
                            }
                            else
                            {
                                code = 0;
                                returnParam.Response.IsSuccess = true;
                                returnParam.ChannelPermissions = ChannelPermissions(Booked.ID);
                                returnParam.MSISDN = param;
                                returnParam.Email = Booked.Registration.Email;
                                returnParam.ChannelID = Booked.Registration.ChannelID;

                            }
                        }
                        else
                        {
                            code = 0;
                            returnParam.Response.IsSuccess = false;
                            returnParam.MSISDN = param;

                        }
                        break;

                }
            }
            resultcode = code;
            return returnParam;
        }
        /// <summary>
        /// ChannelPermissions (can't be used)
        /// </summary>
        /// <param name="regID"></param>
        /// <returns></returns>
        public List<Channel> ChannelPermissions(int regID)
        {
            List<Channel> channels = new List<Channel>();
            Channel ch = new Channel();
            using (WSCEntities db = new WSCEntities())
            {
                var user = db.UserNotificationPermissions.Where(x => x.RegID == regID).ToList();
                var notchannel = db.NotificationChannels.ToList();
                foreach (var channel in user)
                {
                    ch = new Channel
                    {
                        ChannelID = channel.ChannelID,
                        ChannelName = notchannel.FirstOrDefault(x => x.ID == channel.ChannelID).Name
                    };
                    channels.Add(ch);
                }

            }

            return channels;
        }
        /// <summary>
        /// Update Customer Preferences Notification(can't be used)
        /// </summary>
        /// <param name="token"></param>
        /// <param name="deviceID"></param>
        /// <param name="channelID"></param>
        /// <returns></returns>
        private bool UpdateCustomerPreferences(string token, string deviceID, string channelID)
        {
            NotificationWrapper notification = new NotificationWrapper();
            List<string> DeviceIdList = new List<string>();
            List<string> IOSTokenList = null;
            List<string> AndroidTokenList = null;
            DeviceIdList.Add(deviceID);
            if (!string.IsNullOrEmpty(channelID) && channelID.ToLower() == "ios")
            {
                IOSTokenList = new List<string>();
                IOSTokenList.Add(token);
              /*  Task.Run(() =>*/ notification.UpdateCustomerPreferences(new NotificationContract.UpdateCustomerPreferencesRequest() { DeviceId = DeviceIdList, IOSToken = IOSTokenList, OperationType = "DeviceRegistration", /*SMSIsEnable = true, EmailIsEnable = true, InAppIsEnable = true, PushIsEnable = true,*/ userChannelPermission = new NotificationContract.UserChannelPermission(), WaitResponse = false })/*)*/;
                return true;
            }
            else
            {
                AndroidTokenList = new List<string>();
                AndroidTokenList.Add(token);
               /* Task.Run(() =>*/ notification.UpdateCustomerPreferences(new NotificationContract.UpdateCustomerPreferencesRequest() { DeviceId = DeviceIdList, AndroidToken = AndroidTokenList, OperationType = "DeviceRegistration", /*SMSIsEnable = true, EmailIsEnable = true, InAppIsEnable = true, PushIsEnable = true,*/ userChannelPermission = new NotificationContract.UserChannelPermission(), WaitResponse = false })/*)*/;
                return true;
            }
        }
    }
}
