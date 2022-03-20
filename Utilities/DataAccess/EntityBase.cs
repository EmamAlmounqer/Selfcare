using System;
namespace LP.Core.Utilities.DataAccess
{
    [Serializable]
    public class EntityBase<TDataSource>
    {
        protected static string _providerParameterPrefix = DAProvider<TDataSource>.DatabaseProviderParameterPrefix;

        [NonSerialized]
        protected IDAProvider _dataLayer = null;

        public EntityBase(IDAProvider dataLayer)
        {
            _dataLayer = dataLayer;
        }

        public IDAProvider DataLayer
        {
            get { return _dataLayer; }
            set { _dataLayer = value; }
        }
    }
}