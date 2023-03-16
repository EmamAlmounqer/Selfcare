using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.VanityDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.NBO.VanityDetails.API
{
    public class VanityDetailsOperation : OperationBase
    {
        #region Internal Methods
        int regId = 0;
        internal VanityDetailsResponse GetVanityDetails()
        {
            VanityDetailsResponse response = new VanityDetailsResponse();

            if (ClientContext.Instance != null /*&& ClientContext.Instance["Email"] != null*/)
            {
                HttpClientContext.Add("ResponseCode", "9");

                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            VanityManager vanityManager = new VanityManager();

            foreach (var vanity in vanityManager.GetVanityDetails(regId))
            {
                response.VanityDetailsDataContracts.Add(new VanityDetailsData
                {
                    Name = vanity.Name,
                    Price = vanity.Price,
                    Commitment = vanity.Commitment,
                    VanityID = vanity.VanityID,
                    Plans = vanity.Plans,
                    Vanity_Name = vanity.Vanity_Name,
                    Discountprice = vanity.Discountprice,
                    Promotions = vanity.Promotions

                });
            }
            if (response.VanityDetailsDataContracts == null || response.VanityDetailsDataContracts.Count == 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                response.VanityDetailsDataContracts = new List<VanityDetailsData>();
            }
            else
            {


                //deviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];

                // HttpClientContext.Add("uniqueDeviceId", deviceID);
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return response;
        }

        #endregion Internal Methods

    }
}