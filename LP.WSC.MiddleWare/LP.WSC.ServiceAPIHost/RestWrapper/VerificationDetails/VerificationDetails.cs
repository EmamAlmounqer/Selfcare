
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.Serialization;
using System.ServiceModel.Activation;
using LP.WSC.Micro.DataContract.VerificationDetails;

namespace LP.WSC.ServiceAPIHost.RestWrapper.VerificationDetails
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _VerificationDetails : IVerificationDetails
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IVerificationDetails";

        private Service<ISCVerificationDetails> service;
        public _VerificationDetails()
        {
            service = new Service<ISCVerificationDetails>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public booleanResult SaveSignature(string MSISDN,int operation, SignatureId SignatureId)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SaveSignature(MSISDN,operation,SignatureId);
            });
            return returnData;
        }

        public booleanResult SaveVerificationDetails(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, List<Documents> Documents)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SaveVerificationDetails(firstName,surName,dateOfBirth,EIDNumber,issueDate,expriyDate,nationality,idType,Documents);
            });
            return returnData;
        }

        public booleanResult UpdateNumberTagName(string MSISDN, string TagName)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateNumberTagName(MSISDN,TagName);
            });
            return returnData;
        }  
    }
}