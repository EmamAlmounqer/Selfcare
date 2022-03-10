using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;


namespace LP.WSC.Micro.DataContract.CustomerPreferences
{
    [Serializable]
    [DataContract]
    public class UpdateCustomerPreferencesResult : ReturnResponse
    {
  
    }

    [Serializable]
    [DataContract]
    public class GetCustomerPreferencesResult : ReturnResponse
    {
      [DataMember]
      public List<preferences> Preferences { set; get; }
    }
    

    [Serializable]
    [DataContract]
    public class preferences
    {
        [DataMember]
        public int PreferenceID { set; get; }
        [DataMember]
        public string Value { set; get; }
    }


    [Serializable]
    [DataContract]
    public enum Preference
    {
        [EnumMember]
        PostCallNotification = 1
    }


}
