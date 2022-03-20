using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Xml.Serialization;

namespace LP.Core.Utilities.Serialization
{
    public class DictionaryProxy<TKey, TValue>
    {
        public class KeyAndValue
        {
            public TKey Key { get; set; }
            public TValue Value { get; set; }
        }

        public DictionaryProxy()
        {
        }

        public DictionaryProxy(IDictionary<TKey, TValue> original)
        {
            Original = original;
        }

        [XmlIgnore]
        public IDictionary<TKey, TValue> Original { get; set; }

        private Collection<KeyAndValue> _list;

        [XmlElement]
        public Collection<KeyAndValue> KeysAndValues
        {
            get
            {
                if (_list == null)
                {
                    _list = new Collection<KeyAndValue>();
                }

                if (Original == null)
                {
                    return _list;
                }

                _list.Clear();
                foreach (var pair in Original)
                {
                    _list.Add(new KeyAndValue { Key = pair.Key, Value = pair.Value });
                }

                return _list;
            }
        }

        public Dictionary<TKey, TValue> ToDictionary()
        {
            return KeysAndValues.ToDictionary(key => key.Key, value => value.Value);
        }
    }
}