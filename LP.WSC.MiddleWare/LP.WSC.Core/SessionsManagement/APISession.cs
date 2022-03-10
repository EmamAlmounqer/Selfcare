using System.Runtime.Serialization;

namespace LP.WSC.Core.SessionsManagement
{
    [DataContract]
    public class APISession
    {
        [DataMember]
        private DicCollection WSCSession = new DicCollection();

        public string this[string Name]
        {
            get
            {
                while (!ClientContext.FinishGetSession())
                {
                }

                try
                {
                    return WSCSession[Name].value;
                }
                catch { return null; }
            }
            set
            {
                WSCSession[Name].value = value;
                ClientContext.Dirty(true);
            }
        }

        public void Add(string Name, string Value, WSCClientContextOption option = WSCClientContextOption.SavetoDB)
        {
            WSCSession.Add(Name, Value);
            ClientContext.Dirty(true);
        }

        public int Count()
        {
            return WSCSession.Count();
        }

        public DicCollection GetWSCSession()
        {
            return WSCSession;
        }

        public void SetWSCSession(DicCollection dic)
        {
            WSCSession = dic;
        }

        public void Remove(string Key)
        {
            WSCSession.Remove(Key);
        }

        public void Clear()
        {
            WSCSession = new DicCollection();
            ClientContext.Dirty(true);
        }

        public void LocalClear()
        {
            WSCSession = new DicCollection();
        }
    }
}