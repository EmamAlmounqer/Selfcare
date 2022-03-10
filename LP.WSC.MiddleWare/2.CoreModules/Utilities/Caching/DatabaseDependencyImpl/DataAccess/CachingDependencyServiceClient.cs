using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;

namespace LP.Core.Utilities.Caching.DatabaseDependencyImpl.DataAccess
{
    [ServiceContractAttribute()]
    public interface ICachingDependencyService
    {
        [OperationContractAttribute()]
        string[] GetUpdatedDependencies(ref DateTime lastSynchTime);
    }

    public class CachingDependencyServiceClient : ClientBase<ICachingDependencyService>, ICachingDependencyService
    {
        public CachingDependencyServiceClient()
            : base()
        {
        }

        public CachingDependencyServiceClient(string endpointConfigurationName)
            : base(endpointConfigurationName)
        {
        }

        public CachingDependencyServiceClient(string endpointConfigurationName, string remoteAddress)
            : base(endpointConfigurationName, remoteAddress)
        {
        }

        public CachingDependencyServiceClient(string endpointConfigurationName, EndpointAddress remoteAddress)
            : base(endpointConfigurationName, remoteAddress)
        {
        }

        public CachingDependencyServiceClient(System.ServiceModel.Channels.Binding binding, EndpointAddress remoteAddress)
            : base(binding, remoteAddress)
        {
        }

        public string[] GetUpdatedDependencies(ref DateTime lastSynchTime)
        {
            return base.Channel.GetUpdatedDependencies(ref lastSynchTime);
        }
    } 
}
