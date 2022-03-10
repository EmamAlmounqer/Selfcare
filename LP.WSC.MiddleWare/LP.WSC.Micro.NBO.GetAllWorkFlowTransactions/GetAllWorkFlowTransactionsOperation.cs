using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.NBO.GetAllWorkFlowTransactions;


namespace LP.WSC.Micro.NBO.GetAllWorkFlowTransactions
{
    public class GetAllWorkFlowTransactionsOperation : OperationBase
    {
        public List<WorkFlowTransactions> GetAllFlowTransactions(int numberofrecord = 50)
        {
            using (WSCEntities db = new WSCEntities())
            {
                return db.WorkFlow_Transactions.Where(x => !x.IsSent).Select(x => new WorkFlowTransactions { Id = x.ID, BookedNumberId = x.Booked_Number_Id, IsSent = x.IsSent }).Take(numberofrecord).ToList();
            }
        }

    }
}