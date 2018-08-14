using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.Extras;

namespace LP.WSC.Micro.Extras
{
    public class ExtrasOperation : OperationBase
    {

        internal ListResult List()
        {
            
            ListResult List = new ListResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }

            List.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return List;
        }

        internal SelectionResult Selection()
        {

            SelectionResult Selection = new SelectionResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }

            Selection.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Selection;
        }

        

        internal SummaryResult Summary()
        {

            SummaryResult Summary = new SummaryResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }

            Summary.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Summary;
        }

        internal PaymentResult Payment()
        {

            PaymentResult Payment = new PaymentResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }

            Payment.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Payment;
        }

    }

    }

