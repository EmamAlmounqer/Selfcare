using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.IDUpdate
{
    [ServiceContract]
    public interface ISCIDUpdate
    {
        [OperationContract]
        UpdateCustomerIdResult UpdateCustomerId(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType,int gender, List<Documents> Documents);

        [OperationContract]
        UpdateIDForMNPResubmissionResult UpdateIDForMNPResubmission(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, int gender, List<Documents> Documents);


    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/IDUpdate/V1")]
    public interface IIDUpdate
    {
        [OperationContract()]
        [WebInvoke(Method = "POST",
           BodyStyle = WebMessageBodyStyle.Bare, ResponseFormat = WebMessageFormat.Json,
            UriTemplate = "UpdateCustomerId?firstName={firstName}&surName={surName}&dateOfBirth={dateOfBirth}&EIDNumber={EIDNumber}&issueDate={issueDate}&expriyDate={expriyDate}&nationality={nationality}&idType={idType}&gender={Gender}")]
        UpdateCustomerIdResult UpdateCustomerId(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, int gender, List<Documents> Documents);

        [OperationContract()]
        [WebInvoke(Method = "POST",
      BodyStyle = WebMessageBodyStyle.Bare, ResponseFormat = WebMessageFormat.Json,
       UriTemplate = "UpdateIDForMNPResubmission?firstName={firstName}&surName={surName}&dateOfBirth={dateOfBirth}&EIDNumber={EIDNumber}&issueDate={issueDate}&expriyDate={expriyDate}&nationality={nationality}&idType={idType}&gender={Gender}")]
        UpdateIDForMNPResubmissionResult UpdateIDForMNPResubmission(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, int gender, List<Documents> documents);

    }


}
