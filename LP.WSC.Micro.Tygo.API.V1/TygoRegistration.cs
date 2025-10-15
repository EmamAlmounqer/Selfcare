using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoRegistration
    {
        public bool Register(string deviceId, out int result)
        {
            result = 0;
            using (WSCEntities db = new WSCEntities())
            {
                var existRegistration = db.Registration.Where(x => x.DeviceId == deviceId).FirstOrDefault();
                if (existRegistration == null)
                {
                    Registration registration = new Registration()
                    {
                        DateTime = DateTime.Now,
                        AccountStatus = (int)StatusCode.RegisteredInWSC,
                        IsActive = true,
                        DeviceId = deviceId,
                        ProductCode = "1",
                        IsLoggedin = false,
                        IsEmailValidated = false,
                        IsEmailVerified = false,
                        WeightDeliveryQueue = 0,
                        IsDealerReg = false,
                        Email = string.Empty
                    };

                    db.Registration.Add(registration);
                    db.SaveChanges();

                    var newRegistration = db.Registration.Where(x => x.DeviceId == deviceId).FirstOrDefault();
                    HttpClientContext.Add("RegId", newRegistration.ID);
                }
            }
            return true;
        }
    }
}