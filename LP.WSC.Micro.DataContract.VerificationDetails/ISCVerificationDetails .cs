using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.VerificationDetails
{
    [ServiceContract]
    public interface ISCVerificationDetails
    {
        [OperationContract]
        booleanResult SaveVerificationDetails(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, List<Documents> Documents);
        [OperationContract]
        booleanResult SaveSignature(string MSISDN, int operation, SignatureId signatureId);
        [OperationContract]
        booleanResult UpdateNumberTagName(string MSISDN, string tagName);
    }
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
        booleanResult UpdateNumberTagName(string MSISDN, string tagName);

        [OperationContract()]
        [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveSignature?MSISDN={MSISDN}&operation={operation}")]
        booleanResult SaveSignature(string MSISDN, int operation, SignatureId signatureId);
    }
}
