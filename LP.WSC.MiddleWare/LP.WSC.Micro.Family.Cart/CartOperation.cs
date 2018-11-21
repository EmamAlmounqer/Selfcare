using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.PlanServices;
using System.Configuration;

namespace LP.WSC.Micro.Family.Cart
{
    public class CartOperation : OperationBase
    {
        
        public CartSummary Summary()
        {
            decimal multiplier = (decimal)Math.Pow(10, 2);
            CartSummary Response = new CartSummary();
            
            using (WSCEntities db = new WSCEntities())
            {
                try
                {

                    Cart CartObj = new Cart();
                    string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                    string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                    int FatherRegidInt = int.Parse(FatherRegid);
                    var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);

                    List<FamilySimCard> details = new List<FamilySimCard>();
                    List<SubscriptionType> Promotions = new List<SubscriptionType>();
                    details = CartObj.GetNumberDetails(FatherRegidInt);
                   
                    if (details == null)
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Response;
                    }
                    decimal TotalnumberPrice = 0;
                    CartTotal payment = new CartTotal();
                    foreach (FamilySimCard numberPrice in details)
                    {
                       
                         TotalnumberPrice = numberPrice.total + TotalnumberPrice;
                    }
                    decimal _paymnetAmount = Math.Ceiling((TotalnumberPrice) * multiplier) / multiplier;
                    decimal _vatAmount = Math.Ceiling(((_paymnetAmount * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                    decimal _totalVatIncluded = Math.Ceiling((_paymnetAmount + _vatAmount) * multiplier) / multiplier;

                        Response.Payment = new CartTotal { PaymnetAmount = _paymnetAmount,
                        VatAmount = _vatAmount,
                        TotalVatIncluded = _totalVatIncluded
                        };
                    Response.SimCards = details;
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //Response.Payment.PaymnetAmount = Math.Ceiling((TotalnumberPrice) * multiplier) / multiplier;
                    //Response.Payment.VatAmount = Math.Ceiling(((Response.Payment.PaymnetAmount * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                    //Response.Payment.TotalVatIncluded = Math.Ceiling((Response.Payment.PaymnetAmount + Response.Payment.VatAmount) * multiplier) / multiplier;


                }
                catch (Exception ex)
                {
                    
                    Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Response;
                }

                return Response;
            }
        }
    }
}