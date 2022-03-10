using LP.WSC.DataAccess;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text.RegularExpressions;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetStarterPlan;

namespace LP.WSC.Micro.GetStarterPlan
{
    public class GetPlan
    {
        /// <summary>
        /// Get Plan Data 
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public List<PlanData> GetPlanData(out bool response)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var StarterPlan = db.StarterPlan.ToList();
                PlanData result = new PlanData();
                List<PlanData> plandata = new List<PlanData>();
                foreach (StarterPlan item in StarterPlan)
                {
                    result = new PlanData()
                    {
                        Name = item.PlanName,
                        Value = Convert.ToInt32(item.Value),
                        Price = float.Parse(item.Price),
                        Type = item.PlanType,
                        Unit = item.Unit,
                        Validity = item.Validity,
                    };
                    plandata.Add(result);
                }
                response = true;
                return plandata;
            }
        }
    }
           
           
        
 }
