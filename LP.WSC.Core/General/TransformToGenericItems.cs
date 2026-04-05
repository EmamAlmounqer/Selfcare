using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.General
{
    public class TransformToGenericItems
    {
        public static List<Item> ToGenericItems(string data)
        {
            if (string.IsNullOrEmpty(data)) return null;

            List<Item> items = data
                                    .Split(',', (char)StringSplitOptions.RemoveEmptyEntries)
                                    .Select(s => new Item { Value = s.Trim() })
                                     .ToList();
          return items;
        }
        public class Item
        {
            public string Value { get; set; }
        }
    }
}
