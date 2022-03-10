using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.NBO.UpdateWFTransactionsStatus;



namespace LP.WSC.Micro.NBO.UpdateWFTransactionsStatus
{
    public class UpdateWFTransactionsStatusOperation : OperationBase
    {
        public booleanResult UpdateWorkFlowTransactionsStatus(int recordid, bool status)
        {
            booleanResult response = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                bool IsUpdateStatus = false;
                var sqlParamIDParam = new SqlParameter("@ID", recordid);
                sqlParamIDParam.Direction = ParameterDirection.Input;
                var sqlResultParam = new SqlParameter("@Result", SqlDbType.Bit);
                sqlResultParam.Direction = ParameterDirection.Output;
                db.Database.ExecuteSqlCommand("SP_IsSendStatus @ID, @Result out", sqlParamIDParam, sqlResultParam);
                IsUpdateStatus = (bool)sqlResultParam.Value;
                if (IsUpdateStatus)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    response.result = true;
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                    response.result = false;
                }
            }

            return response;
        }


    }
}