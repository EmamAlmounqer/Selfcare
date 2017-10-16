using System.Collections;
using System.Collections.Generic;

namespace LP.WSC.Core.SessionsManagement
{
    public enum WSCClientContextOption
    {
        SavetoDB = 0,
        ClearOnRequestEnd = 1
    }

    public class WSCDic
    {
        public string Id { get; set; }

        public string value { get; set; }
        public WSCClientContextOption option { get; set; }
        public WSCDic() {
            option = WSCClientContextOption.SavetoDB;
        }
    }

    public class DicCollection : IEnumerable<WSCDic>
    {
        private List<WSCDic> list = new List<WSCDic>();

        public void Add(string id, string value, WSCClientContextOption option = WSCClientContextOption.SavetoDB)
        {
            if (this[id] != null)
            { this[id] = new WSCDic() { value = value, Id = id, option = option }; return; }


            WSCDic dic = new WSCDic() { value = value, Id = id, option = option };
            list.Add(dic);
        }

        public int Count()
        {
            return list.Count;
        }

        public void Remove(string id)
        {
            list.Remove(this[id]);
        }

        public WSCDic this[string id]
        {
            get { return list.Find(f => f.Id == id); }
            set {
                
                var result = list.Find(f => f.Id == id);

                result.value = value.value;
                result.option = value.option;
            }
        }

        public IEnumerator<WSCDic> GetEnumerator()
        {
            return list.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)list).GetEnumerator();
        }
    }
}