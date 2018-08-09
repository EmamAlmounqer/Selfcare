using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.ScheduledActions;


namespace LP.WSC.Micro.GetScheduledActions.API
{
    public class GetScheduledActionsOperation : OperationBase
    {
        public ScheduledActions GetScheduledActions()
        {
            ScheduledActions Response = new ScheduledActions();
            string Email = string.Empty;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            GetScheduledActions GetScheduledActionsObj = new GetScheduledActions();

            int responseCode = -1;
            Response = GetScheduledActionsObj._GetScheduledActions(regId, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }


    }
}