
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using LP.WSC.Micro.DataContract.VerificationDetails;

namespace LP.WSC.ServiceAPIHost.RestWrapper.VerificationDetails
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/VerificationDetails/V1")]
    public interface IVerificationDetails
    {

        [OperationContract()]
        [WebInvoke(Method = "POST",
           BodyStyle = WebMessageBodyStyle.Bare, ResponseFormat = WebMessageFormat.Json,
            UriTemplate = "SaveVerificationDetails?firstName={firstName}&surName={surName}&dateOfBirth={dateOfBirth}&EIDNumber={EIDNumber}&issueDate={issueDate}&expriyDate={expriyDate}&nationality={nationality}&idType={idType}")]
        booleanResult SaveVerificationDetails(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, List<Documents> Documents);

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "UpdateNumberTagName?MSISDN={MSISDN}&TagName={TagName}")]
        booleanResult UpdateNumberTagName(string MSISDN, string TagName);

        [OperationContract()]
        [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveSignature?MSISDN={MSISDN}&operation={operation}")]
        booleanResult SaveSignature(string MSISDN, int operation, SignatureId SignatureId);


    }
}