using LP.WSC.Core.PromotionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.PromotionServices
{
   public class PromotionServices : IDisposable
    {
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public PromotionBenefit EvaluatePromotion(int productCode, int promotionId, string pluginCode, string msisdn, int[] serviceIds, System.Collections.Generic.Dictionary<string, string> promotionDetails)
        {
            PromotionBenefit EvaluatePromotion = new PromotionBenefit();
            try
            {
                using (PromotionServiceClient client = new PromotionServiceClient())
                {
                    EvaluatePromotion = client.EvaluatePromotion(productCode, promotionId, pluginCode, msisdn, serviceIds, promotionDetails);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("EvaluatePromotion", "", ex);
            }
            return EvaluatePromotion;
        }

    }
}
