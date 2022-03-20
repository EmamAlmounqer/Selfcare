using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.BusinessSettings;

namespace LP.WSC.Micro.BusinessSettings.API
{
    public class BusinessSettings
    {
        /// <summary>
        /// Get Business Configuration
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public List<DataContact.BusinessSettings.settings> GetBusinessConfiguration(out bool response)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var businesssettings = db.BusinessSettings.ToList();
                DataContact.BusinessSettings.settings result = new DataContact.BusinessSettings.settings();
                List<DataContact.BusinessSettings.settings> setting = new List<DataContact.BusinessSettings.settings>();
                foreach (var item in businesssettings)
                {
                    result = new DataContact.BusinessSettings.settings()
                    {
                        key = item.Key,
                        value = item.Value
                    };
                    if (result.value.Contains("\\n"))
                    {
                        result.value = @result.value.Replace("\\n", "\n");
                    }
                    setting.Add(result);
                }
                response = true;
                return setting;
            }
        }
    }
}