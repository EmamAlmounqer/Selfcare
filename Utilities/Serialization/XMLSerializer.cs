using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace LP.Core.Utilities.Serialization
{
    public class XMLSerializer
    {
        public static string Serialize<T>(T t)
        {
            StringBuilder stringBuilder = new StringBuilder();
            using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
            {
                new XmlSerializer(typeof(T)).Serialize(xmlWriter, t);
                return stringBuilder.ToString();
            }
        }

        public static T Deserialize<T>(string xmlString)
        {
            using (TextReader reader = new StringReader(xmlString))
            {
                return (T)new XmlSerializer(typeof(T)).Deserialize(reader);
            }
        }
    }
}