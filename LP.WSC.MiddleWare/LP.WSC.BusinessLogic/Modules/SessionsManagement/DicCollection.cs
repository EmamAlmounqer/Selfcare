using System.Collections;
using System.Collections.Generic;

namespace LP.WSC.BusinessLogic.Modules.SessionsManagement
{
    public class WSCDic
    {
        public string Id { get; set; }

        public string value { get; set; }
    }

    public class DicCollection : IEnumerable<WSCDic>
    {
        private List<WSCDic> list = new List<WSCDic>();

        public void Add(string id, string value)
        {
            if (this[id] != null)
            { this[id] = new WSCDic() { value = value, Id = id }; return;}
               

            WSCDic dic = new WSCDic() { value = value, Id = id };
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
            set { list.Find(f => f.Id == id).value = value.value; }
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