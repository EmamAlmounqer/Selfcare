using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.DataAccess;

namespace LP.WSC.WindowsHost.Classes
{

    public class ServiceHandlerFactory:IServiceHandlerFactory
    {
        private const int oneTimeRechargeService = (int)LP.WSC.BusinessLogic.Modules.Services.OneTimeRecharge;
        private const int payPostPaidBillService = (int)LP.WSC.BusinessLogic.Modules.Services.PayPostPaidBill;
        private const int increaseCreditLimitService = (int)LP.WSC.BusinessLogic.Modules.Services.IncreaseCreditLimit;
        private const int VerifyCCService = (int)LP.WSC.BusinessLogic.Modules.Services.VerifyCC;
        private const int ExchangePricePlanService = (int)LP.WSC.BusinessLogic.Modules.Services.ExchangePP;


        public IServiceHandler CreateService(int serviceID, WSCEntities dbContext, PaymentTransactions paymenttransaction)
        {
            switch (serviceID)
            {
                case (oneTimeRechargeService):
                    return new OneTimeRechargeServiceHandler(dbContext,paymenttransaction);
                case (payPostPaidBillService):
                    return new PostPaidBillServiceHandler(dbContext, paymenttransaction);
                case (increaseCreditLimitService):
                    return new IncreaseCreditLimitServiceHandler(dbContext, paymenttransaction);
                case (VerifyCCService):
                    return new VerifyCCServiceHandler(dbContext, paymenttransaction);
                case (ExchangePricePlanService):
                    return new ExchangePricePlanHandler(dbContext, paymenttransaction);
                default:
                    return null;
            }
        }
    }
}
    
    
