using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;


namespace LP.WSC.Micro.DataContract.Activations
{
    [ServiceContract]
    public interface ISCActivation
    {
        [OperationContract]
        ModulesResponse Activation(string bookingcode, string SIMnumber);

      
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Activation/V1")]
    public interface IActivationSIM
    {
       

       
    }
}






