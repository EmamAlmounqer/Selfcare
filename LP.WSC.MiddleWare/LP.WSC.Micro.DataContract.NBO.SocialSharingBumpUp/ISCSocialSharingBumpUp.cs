using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.NBO.SocialSharingBumpUp
{
    [ServiceContract]
    public interface ISCSocialSharingBumpUp
    {
      [OperationContract]
      booleanResult QueueBumpUpUsingSocialSharing(int SocialSharingType);
    }
}
