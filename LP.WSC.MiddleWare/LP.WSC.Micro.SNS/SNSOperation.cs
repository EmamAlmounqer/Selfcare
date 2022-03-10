using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using System.Data;
using System.ServiceModel;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Micro.DataContract.SNS;

namespace LP.WSC.Micro.SNS
{
    public class SNSOperation : OperationBase
    {
        public SaveCustomerSelectionResponse SaveCustomerSelection(string email, string number, string planIds, string customerName)
        {
            SaveCustomerSelectionResponse booleanResultobj = new SaveCustomerSelectionResponse();
            SNS SNSObj = new SNS();
            int result;
            booleanResultobj.Response.IsSuccess = SNSObj.SaveCustomerSelection(email, number, planIds, customerName, out result);
            if (booleanResultobj.Response.IsSuccess == true)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (result == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidplanIDsFormat].Result;
            }
            else if (result == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.AllFieldsAreRequired].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }
    }
}