using LP.WSC.Core.Utilites;
using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace LP.WSC.Micro.DataContact.DeliveryShipaCallBackService
{
	[ServiceContract]
	public interface ISCSupportService
	{
        [OperationContract]
        Boolean ShipaCallBackService(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, bool CODAmountCollected);

    }
}