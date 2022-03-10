using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.IO;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Linq;

namespace LP.Utilities
{
	public static class XmlUtils
	{			 		
		private static XmlSerializerFactory _Factory = new XmlSerializerFactory();
		private static object _Lock = new object();

		#region Serialization

		public static XmlDocument SerializeAsDoc(this object obj)
		{
			return SerializeAsDoc(obj, new XmlDocument(), null);
		}

		public static XmlDocument SerializeAsDoc(this object obj, XmlSerializingOptions options)
		{
            return SerializeAsDoc(obj, new XmlDocument(), options);
		}

        public static XmlDocument SerializeAsDoc(this object obj, XmlDocument xdoc)
        {
            return SerializeAsDoc(obj, xdoc, null);
        }

        public static XmlDocument SerializeAsDoc(this object obj, XmlDocument xdoc, XmlSerializingOptions options)
        {
            var xml = Serialize(obj, options);
            xdoc.LoadXml(xml);
            return xdoc;
        }

		public static string Serialize(this object obj)
		{
			return Serialize(obj, null);
		}

		public static string Serialize(this object obj, XmlSerializingOptions options)
		{
			byte[] bs;
			string dataSerialized = string.Empty;

			if (obj == null)
				return string.Empty;
			options = options ?? new XmlSerializingOptions();


			using (MemoryStream stream = new MemoryStream())
			{
				XmlWriterSettings settings = _MapToWriterSettings(options);

				using (XmlWriter writer = XmlWriter.Create(stream, settings))
				{
					Serialize(obj, options, writer);
					writer.Flush();
					bs = stream.ToArray();

					dataSerialized = settings.Encoding.GetString(bs);
				}
			}

			if (!options.BOM)
				dataSerialized = options.Encoding.GetString(TextUtils.RemoveBom(options.Encoding.GetBytes(dataSerialized)));
			return dataSerialized;
		}

		public static void Serialize(this object obj, XmlSerializingOptions options, XmlWriter writer)
		{
			if (obj == null)
				return;
			options = options ?? new XmlSerializingOptions();

			Type type = obj.GetType();
			if (options.IsProxy || type.Module.FullyQualifiedName == "<In Memory Module>")
			{
				type = type.BaseType;
			}

			XmlSerializer serializer = null;
			lock (_Lock)
			{
                //serializer = _Factory.CreateSerializer(type, options.Namespace) ?? new XmlSerializer(type, options.Namespace);
                serializer = new XmlSerializer(type, options.Namespace);
			}

			XmlSerializerNamespaces ns = new XmlSerializerNamespaces();

			if (options.Namespace != null)
				ns.Add(string.Empty, options.Namespace);

			if (options.DefaultNamespaces == XmlDefaultNamespacesOptions.Omit
				|| (options.DefaultNamespaces == XmlDefaultNamespacesOptions.EmitIfNamespaceExists && options.Namespace == null))
			{
				ns.Add(string.Empty, string.Empty);
			}

			serializer.Serialize(writer, obj, ns, null);
		}

		public static T Deserialize<T>(string obj, XmlSerializingOptions options)
			where T : class
		{
			return (T)Deserialize(obj, typeof(T), options);
		}

		public static object Deserialize(string data, Type type, XmlSerializingOptions options)
		{
			string dataSerialized = string.Empty;

			if (string.IsNullOrEmpty(data))
				return null;
			options = options ?? new XmlSerializingOptions();


			using (StringReader stream = new StringReader(data))
			{
				XmlReaderSettings settings = _MapToReaderSettings(options);

				using (XmlReader reader = XmlReader.Create(stream, settings))
				{
					XmlSerializer serializer = null;
					lock (_Lock)
					{
                        serializer = new XmlSerializer(type, options.Namespace);
                        //serializer = _Factory.CreateSerializer(type, options.Namespace);
					}

					object obj = serializer.Deserialize(reader);
					return obj;
				}
			}
		}

		#endregion

		#region Serialization private members

		private static XmlReaderSettings _MapToReaderSettings(XmlSerializingOptions options)
		{
			XmlReaderSettings settings = new XmlReaderSettings();
			settings.CheckCharacters = options.CheckChars;
			settings.IgnoreWhitespace = options.IgnoreWhitespace;
			return settings;
		}

		private static XmlReaderSettings _MapToReaderSettings<T>(KeyValueOptions<T> options)
			where T : class
		{
			XmlReaderSettings settings = new XmlReaderSettings();
			settings.CheckCharacters = options.CheckChars;
			return settings;
		}

		private static XmlWriterSettings _MapToWriterSettings(XmlSerializingOptions options)
		{
			XmlWriterSettings settings = new XmlWriterSettings();
			settings.OmitXmlDeclaration = !options.EmitXmlDeclaration;
			settings.Indent = options.Indent;
			settings.Encoding = options.Encoding;
			settings.CheckCharacters = options.CheckChars;
			return settings;
		}

		#endregion

		#region Lists

		public static string DictionaryToXml<K, V>(this IDictionary<K, V> dictionary, KeyValueOptions<V> options)
			where V : class
		{
			var elements = from pair in dictionary
						   select new System.Xml.Linq.XElement(options.Item,
							   new System.Xml.Linq.XAttribute(options.Key, options.KeyFormatter(pair.Key)),
							   new System.Xml.Linq.XAttribute(options.Value, options.ValueFormatter(pair.Value)),
							   new System.Xml.Linq.XAttribute(options.Type, options.TypeFormatter(pair.Value.GetType())));

			System.Xml.Linq.XElement root = new System.Xml.Linq.XElement(options.Root, elements);
			return root.ToString(options.Indent ? System.Xml.Linq.SaveOptions.None : System.Xml.Linq.SaveOptions.DisableFormatting);
		}

		public static string ListToXml<T>(this IEnumerable<T> list, KeyValueOptions<T> options)
			where T : class
		{
			List<System.Xml.Linq.XElement> elements = new List<System.Xml.Linq.XElement>();

			int i = 0;
			foreach(var t in list)
			{
				elements.Add(new System.Xml.Linq.XElement(options.Item,
							   new System.Xml.Linq.XAttribute(options.Key, options.KeyFormatter(i)),
							   new System.Xml.Linq.XAttribute(options.Value, options.ValueFormatter(t)),
							   new System.Xml.Linq.XAttribute(options.Type, options.TypeFormatter(t.GetType()))));
				i++;
			}

			System.Xml.Linq.XElement root = new System.Xml.Linq.XElement(options.Root, elements);
			return root.ToString(options.Indent ? System.Xml.Linq.SaveOptions.None : System.Xml.Linq.SaveOptions.DisableFormatting);
		}

		public static IDictionary<string, V> XmlToDictionary<V>(this string xml, KeyValueOptions<V> options)
			where V : class
		{
			using (StringReader stream = new StringReader(xml))
			{
				XmlReaderSettings settings = _MapToReaderSettings<V>(options);
				using (XmlReader reader = XmlReader.Create(stream, settings))
				{
					var root = System.Xml.Linq.XElement.Load(reader);
					var elements = from e in root.Elements(XName.Get(options.Item))
								   select new
								   {
									   Key = e.Attribute(XName.Get(options.Key)).Value,
									   Value = options.ValueConverter(e.Attribute(XName.Get(options.Value)).Value, e.Attribute(XName.Get(options.Type)).Value)
								   };

					return elements.ToDictionary(k => k.Key, v => v.Value);
				}
			}
		}

		public static IList<T> XmlToList<T>(this string xml, KeyValueOptions<T> options)
			 where T : class
		{
			using (StringReader stream = new StringReader(xml))
			{
				XmlReaderSettings settings = _MapToReaderSettings<T>(options);
				using (XmlReader reader = XmlReader.Create(stream, settings))
				{
					var root = System.Xml.Linq.XElement.Load(reader);
					var elements = from e in root.Elements(XName.Get(options.Item))
								   select options.ValueConverter(e.Attribute(XName.Get(options.Value)).Value, e.Attribute(XName.Get(options.Type)).Value);

					return elements.ToList<T>();
				}
			}
		}

		#endregion

		public static XElement CheckXmlRoot(XElement data, string rootName)
		{
			if (data.Name != rootName)
			{
				XElement root = new XElement(rootName);
				root.Add(data);
				return new XElement(root); //Create a newe XElement to address a problem in Linq2Sql with xml fields
			}
			return new XElement(data);
		}

	}

	public class XmlSerializingOptions
	{
		public XmlSerializingOptions()
		{
			this.EmitXmlDeclaration = false;
			this.Indent = false;
			this.Encoding = Encoding.UTF8;
			this.CheckChars = false;
			this.IgnoreWhitespace = true;
			this.BOM = false;
			this.IsProxy = false;
			this.DefaultNamespaces = XmlDefaultNamespacesOptions.EmitIfNamespaceExists;
		}

		public bool EmitXmlDeclaration { get; set; }
		public bool Indent { get; set; }
		public bool CheckChars { get; set; } 
		public bool IgnoreWhitespace { get; set; }
		public bool BOM { get; set; }
		public bool IsProxy { get; set; }
		public string Namespace { get; set; }
		public XmlDefaultNamespacesOptions DefaultNamespaces { get; set; }
		public Encoding Encoding { get; set; }
	}

	public delegate string XmlFormat(object data);
	public delegate T XmlConvert<T>(string value, string type);

	public enum XmlDefaultNamespacesOptions
	{
		Omit,
		Emit,
		EmitIfNamespaceExists
	}

	public class KeyValueOptions<T>
		where T : class
	{
		private static XmlFormat DefaultFormatter;
		private static XmlConvert<T> DefaultConverter;

		static KeyValueOptions()
		{
			DefaultFormatter = new XmlFormat(Format);
			DefaultConverter = new XmlConvert<T>(Convert);
		}

		public KeyValueOptions()
		{
			this.Indent = false;
			this.Root = "List";
			this.Item = "Item";
			this.Key = "key";
			this.Value = "v";
			this.CheckChars = false;

			this.KeyFormatter = DefaultFormatter;
			this.ValueFormatter = DefaultFormatter;
			this.TypeFormatter = DefaultFormatter;

			this.ValueConverter = DefaultConverter;
			this.KeyConverter = DefaultConverter;
		}

		public XmlFormat KeyFormatter { get; set; }
		public XmlFormat ValueFormatter { get; set; }
		public XmlFormat TypeFormatter { get; set; }
		public XmlConvert<T> ValueConverter { get; set; }
		public XmlConvert<T> KeyConverter { get; set; }
		public bool CheckChars { get; set; }
		public bool Indent { get; set; }
		public string Root { get; set; }
		public string Item { get; set; }
		public string Key { get; set; }
		public string Value { get; set; }
		public string Type { get; set; }

		private static string Format(object data)
		{
			if (data == null)
				return string.Empty;
			return data.ToString();
		}

		private static T Convert(string value, string type)
		{
			return value as T;
		}
	}
}
