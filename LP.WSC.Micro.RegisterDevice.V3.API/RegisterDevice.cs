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
using System;
using System.Collections.Generic;

namespace LP.WSC.Micro.RegisterDevice.V3.API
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
        public bool DeviceRegistration(string Token, string DeviceID, DeviceDetailsV2 DeviceDetails)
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
                    //---update Device Property ---// 
                    List<DeviceProperty> deviceDetails = db.DeviceProperty.Where(x => x.DeviceId == DeviceID).ToList();

                    if (DeviceDetails != null)
                    {
                        if (DeviceDetails.adid != null && DeviceDetails.adid != string.Empty)
                        {
                            DeviceProperty _adid = deviceDetails.FirstOrDefault(x => x.Key == "adid");

                            if (_adid != null)
                            {
                                _adid.Value = DeviceDetails.adid;
                            }
                            else
                            {
                                DeviceProperty deviceDetail = new DeviceProperty();
                                deviceDetail.Key = "adid";
                                deviceDetail.Value = DeviceDetails.adid;
                                deviceDetail.DeviceId = userDevices.ID;
                                db.DeviceProperty.Add(deviceDetail);
                            }
                        }

                        if (DeviceDetails.android_id != null && DeviceDetails.android_id != string.Empty)
                        {
                            DeviceProperty _android_id = deviceDetails.FirstOrDefault(x => x.Key == "android_id");

                            if (_android_id != null)
                            {
                                _android_id.Value = DeviceDetails.android_id;
                            }
                            else
                            {
                                DeviceProperty deviceDetail = new DeviceProperty();
                                deviceDetail.Key = "android_id";
                                deviceDetail.Value = DeviceDetails.android_id;
                                deviceDetail.DeviceId = userDevices.ID;
                                db.DeviceProperty.Add(deviceDetail);
                            }
                        }

                        if (DeviceDetails.IDFA != null && DeviceDetails.IDFA != string.Empty)
                        {
                            DeviceProperty _IDFA = deviceDetails.FirstOrDefault(x => x.Key == "IDFA");

                            if (_IDFA != null)
                            {
                                _IDFA.Value = DeviceDetails.IDFA;
                            }
                            else
                            {
                                DeviceProperty deviceDetail = new DeviceProperty();
                                deviceDetail.Key = "IDFA";
                                deviceDetail.Value = DeviceDetails.IDFA;
                                deviceDetail.DeviceId = userDevices.ID;
                                db.DeviceProperty.Add(deviceDetail);
                            }
                        }
                        if (DeviceDetails.IDFV != null && DeviceDetails.IDFV != string.Empty)
                        {
                            DeviceProperty _IDFV = deviceDetails.FirstOrDefault(x => x.Key == "IDFV");

                            if (_IDFV != null)
                            {
                                _IDFV.Value = DeviceDetails.IDFV;
                            }
                            else
                            {
                                DeviceProperty deviceDetail = new DeviceProperty();
                                deviceDetail.Key = "IDFV";
                                deviceDetail.Value = DeviceDetails.IDFV;
                                deviceDetail.DeviceId = userDevices.ID;
                                db.DeviceProperty.Add(deviceDetail);
                            }
                        }

                        if (DeviceDetails.gps_adid != null && DeviceDetails.gps_adid != string.Empty)
                        {
                            DeviceProperty _gps_adid = deviceDetails.FirstOrDefault(x => x.Key == "gps_adid");

                            if (_gps_adid != null)
                            {
                                _gps_adid.Value = DeviceDetails.gps_adid;
                            }
                            else
                            {
                                DeviceProperty deviceDetail = new DeviceProperty();
                                deviceDetail.Key = "gps_adid";
                                deviceDetail.Value = DeviceDetails.gps_adid;
                                deviceDetail.DeviceId = userDevices.ID;
                                db.DeviceProperty.Add(deviceDetail);
                            }
                        }
                        if (DeviceDetails.app_version != null && DeviceDetails.app_version != string.Empty)
                        {
                            DeviceProperty _app_version = deviceDetails.FirstOrDefault(x => x.Key == "app_version");

                            if (_app_version != null)
                            {
                                _app_version.Value = DeviceDetails.app_version;
                            }
                            else
                            {
                                DeviceProperty deviceDetail = new DeviceProperty();
                                deviceDetail.Key = "app_version";
                                deviceDetail.Value = DeviceDetails.app_version;
                                deviceDetail.DeviceId = userDevices.ID;
                                db.DeviceProperty.Add(deviceDetail);
                            }
                        }

                        if (DeviceDetails.adjust_data != null && DeviceDetails.adjust_data != string.Empty)
                        {
                            DeviceProperty _adjust_data = deviceDetails.FirstOrDefault(x => x.Key == "adjust_data");

                            if (_adjust_data != null)
                            {
                                _adjust_data.Value = DeviceDetails.adjust_data;
                            }
                            else
                            {
                                DeviceProperty deviceDetail = new DeviceProperty();
                                deviceDetail.Key = "adjust_data";
                                deviceDetail.Value = DeviceDetails.adjust_data;
                                deviceDetail.DeviceId = userDevices.ID;
                                db.DeviceProperty.Add(deviceDetail);
                            }
                        }


                        if (DeviceDetails.tracking_consent.ToString() != null && DeviceDetails.tracking_consent.ToString() != string.Empty)
                        {
                            DeviceProperty _adjust_data = deviceDetails.FirstOrDefault(x => x.Key == "tracking_consent");

                            if (_adjust_data != null)
                            {
                                _adjust_data.Value = DeviceDetails.tracking_consent.ToString();
                            }
                            else
                            {
                                DeviceProperty deviceDetail = new DeviceProperty();
                                deviceDetail.Key = "tracking_consent";
                                deviceDetail.Value = DeviceDetails.tracking_consent.ToString();
                                deviceDetail.DeviceId = userDevices.ID;
                                db.DeviceProperty.Add(deviceDetail);
                            }
                        }


                        db.SaveChanges();
                    }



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

                        if (DeviceDetails.app_version != null && DeviceDetails.app_version != string.Empty)
                        {
                            DeviceProperty deviseDetail = new DeviceProperty();
                            deviseDetail.Key = "app_version";
                            deviseDetail.Value = DeviceDetails.app_version;
                            deviseDetail.DeviceId = userDevices.ID;
                            db.DeviceProperty.Add(deviseDetail);
                        }

                        if (DeviceDetails.adjust_data != null && DeviceDetails.adjust_data != string.Empty)
                        {
                            DeviceProperty deviseDetail = new DeviceProperty();
                            deviseDetail.Key = "adjust_data";
                            deviseDetail.Value = DeviceDetails.adjust_data;
                            deviseDetail.DeviceId = userDevices.ID;
                            db.DeviceProperty.Add(deviseDetail);
                        }

                        if (DeviceDetails.tracking_consent)
                        {
                            DeviceProperty deviseDetail = new DeviceProperty();
                            deviseDetail.Key = "tracking_consent";
                            deviseDetail.Value = DeviceDetails.tracking_consent.ToString();
                            deviseDetail.DeviceId = userDevices.ID;
                            db.DeviceProperty.Add(deviseDetail);
                        }
                        else
                        {
                            DeviceProperty deviseDetail = new DeviceProperty();
                            deviseDetail.Key = "tracking_consent";
                            deviseDetail.Value = DeviceDetails.tracking_consent.ToString();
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
                Task.Run(() => notification.UpdateCustomerPreferences(new NotificationContract.UpdateCustomerPreferencesRequest() { DeviceId = DeviceIdList, IOSToken = IOSTokenList, OperationType = "DeviceRegistration", /*SMSIsEnable = true, EmailIsEnable = true, InAppIsEnable = true, PushIsEnable = true,*/ userChannelPermission = new NotificationContract.UserChannelPermission(), WaitResponse = false }))/*)*/;
                return true;
            }
            else
            {
                AndroidTokenList = new List<string>();
                AndroidTokenList.Add(token);
                Task.Run(() => notification.UpdateCustomerPreferences(new NotificationContract.UpdateCustomerPreferencesRequest() { DeviceId = DeviceIdList, AndroidToken = AndroidTokenList, OperationType = "DeviceRegistration", /*SMSIsEnable = true, EmailIsEnable = true, InAppIsEnable = true, PushIsEnable = true,*/ userChannelPermission = new NotificationContract.UserChannelPermission(), WaitResponse = false }))/*)*/;
                return true;
            }
        }
    }
}