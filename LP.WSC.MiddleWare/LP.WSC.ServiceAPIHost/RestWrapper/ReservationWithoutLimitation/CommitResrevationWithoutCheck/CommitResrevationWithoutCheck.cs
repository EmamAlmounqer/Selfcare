using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using LP.WSC.Core.General;
using System.ServiceModel.Activation;
using LP.WSC.Micro.DataContract.NBO.CommitReservationWithoutCheck;


namespace LP.WSC.ServiceAPIHost.RestWrapper.CommitResrevationWithoutCheck
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _CommitResrevationWithoutCheck : ICommitResrevationWithoutCheck
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ICommitResrevationWithoutCheck";

        private Service<ISCCommitReservationWithoutCheck> service;
        public _CommitResrevationWithoutCheck()
        {
            service = new Service<ISCCommitReservationWithoutCheck>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public CommitResult commitReservationWithoutCheck(string bookingCode)
        {
            CommitResult returnData = null;
            service.Use(client =>
            {
                returnData = client.commitReservationWithoutCheck(bookingCode);
            });
            return returnData;
        }
    }
}