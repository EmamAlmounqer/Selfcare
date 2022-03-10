using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Globalization;
using System.Reflection;
using System.Resources;

namespace LP.Utilities
{
	[Serializable]
	public enum DataType
	{
		String = 's',
		Int = 'i',
		Dec = 'n',
		Bool = 'b',
		Date = 'd',
		Time = 't',
		DateTime = ':',
		GUID = 'u'
	}

	public static class DateUtils
	{
		/// <summary>
		/// yyyy-MM-dd HH:mm:ss
		/// </summary>
		public const string DATETIME_FORMAT_120 = "yyyy-MM-dd HH:mm:ss";
		/// <summary>
		/// yyyy-MM-dd HH:mm:ss.fff
		/// </summary>
		public const string DATETIME_FORMAT_25 = "yyyy-MM-dd HH:mm:ss.fff";
		/// <summary>
		/// yyyyMMddHHmmss
		/// </summary>
		public const string DATETIME_FORMAT_A2A = "yyyyMMddHHmmss";

		/// <summary>
		/// yyyy-MM-ddTHH:mm:ss.fff
		/// </summary>
		public const string DATETIME_FORMAT_126 = "yyyy-MM-ddTHH:mm:ss.fff";
		/// <summary>
		/// HH:mm:ss.fff
		/// </summary>
		public const string DATETIME_FORMAT_114 = "HH:mm:ss.fff";
		/// <summary>
		/// HH:mm:ss
		/// </summary>
		public const string DATETIME_FORMAT_114B = "HH:mm:ss";

		/// <summary>
		/// yyyyMMdd
		/// </summary>
		public const string DATETIME_FORMAT_112 = "yyyyMMdd";
		/// <summary>
		/// dd/MM/yyyy
		/// </summary>
		public const string DATETIME_FORMAT_103 = "dd/MM/yyyy";
		/// <summary>
		/// dd-MM-yyyy
		/// </summary>
		public const string DATETIME_FORMAT_105 = "dd-MM-yyyy";
		/// <summary>
		/// MM/dd/yyyy
		/// </summary>
		public const string DATETIME_FORMAT_101 = "MM/dd/yyyy";
		/// <summary>
		/// MM-dd-yyyy
		/// </summary>
		public const string DATETIME_FORMAT_110 = "MM-dd-yyyy";

		public static readonly DateTime MinDate = new DateTime(1900, 1, 1);

		public static readonly string[] DATE_FORMATS = new string[] { DATETIME_FORMAT_120, DATETIME_FORMAT_25, DATETIME_FORMAT_A2A,
				DATETIME_FORMAT_112, DATETIME_FORMAT_103, DATETIME_FORMAT_105, DATETIME_FORMAT_101, DATETIME_FORMAT_110,
				DATETIME_FORMAT_126, DATETIME_FORMAT_114, DATETIME_FORMAT_114B };

		public static DateTime Trim(this DateTime dt)
		{
			return dt.Trim(DateTimeKind.Local);
		}

		public static DateTime Trim(this DateTime dt, DateTimeKind datetimeKind)
		{
			return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second, datetimeKind);
		}
	}

	public static class EnumUtils
	{
		public static object Cast(string value, Type enumType)
		{
			return Cast(value, enumType, false);
		}

		public static object Cast(string value, Type enumType, bool raiseError)
		{
			if (!raiseError && !Enum.IsDefined(enumType, value))
				return 0;
			return Enum.Parse(enumType, value);
		}

		public static T Cast<T>(string value) 
			where T : struct, IConvertible
		{
			return (T)Cast(value, typeof(T), false);
		}

		public static T Cast<T>(string value, bool raiseError)
			where T : struct, IConvertible
		{
			return (T)Cast(value, typeof(T), raiseError);
		}
	}

	public static class GeneralUtils
	{
		public static bool HasFlag(this int value, int flag)
		{
			return (value & flag) == flag;
		}

		public static int AddFlag(this int value, int flag)
		{
			return value | flag;
		}

		public static T Value<T>(this Nullable<T> n)
			where T : struct
		{
			if (n.HasValue)
				return n.Value;
			return new T();
		}

		public static bool IsNullOrEmpty<T>(this IList<T> list)
		{
			return list == null || list.Count == 0 || list.All(x => x == null); 
		}

		public static bool IsNullOrWhiteSpace(this string value)
		{
			if (value != null)
			{
				for (int i = 0; i < value.Length; i++)
				{
					if (!char.IsWhiteSpace(value[i]))
					{
						return false;
					}
				}
			}
			return true;
		}

		private static Dictionary<string, Type> _TypeMap = new Dictionary<string, Type> { 
		{"string", typeof(string)},
		{"int", typeof(int)},
		{"bool", typeof(bool)},
		{"decimal", typeof(decimal)},
		{"date", typeof(DateTime)},
		{"datetime", typeof(DateTime)},
		{"time", typeof(TimeSpan)},
		{"timespan", typeof(TimeSpan)},
		{"guid", typeof(Guid)}
		};

		public static object Convert(this string val, string typeName, out bool valid)
		{
			Type type;
			if (!_TypeMap.TryGetValue(typeName, out  type))
				type = Type.GetType(typeName);

			return Convert(val, type, out valid);
		}

		public static object Convert(this string val, string typeName)
		{
			Type type;
			if (!_TypeMap.TryGetValue(typeName, out  type))
				type = Type.GetType(typeName);

			return Convert(val, type);
		}

		public static object Convert(this string val, Type type)
		{
			bool valid;
			return Convert(val, type, out valid);
		}

		public static object Convert(this string val, Type type, out bool valid)
		{
			valid = false;
			if (type == typeof(string))
			{
				valid = true;
				return val;
			}
			if (type == typeof(bool))
				return Convert(val, DataType.Bool, out valid);
			if (type == typeof(DateTime))
				return Convert(val, DataType.DateTime, out valid);
			if (type == typeof(TimeSpan))
				return Convert(val, DataType.Time, out valid);
			if (type == typeof(Decimal))
				return Convert(val, DataType.Dec, out valid);
			if (type == typeof(int))
				return Convert(val, DataType.Int, out valid);
			if (type == typeof(Guid))
				return Convert(val, DataType.GUID, out valid);
			return null;
		}

		public static object Convert(this string val, DataType type)
		{
			bool valid;
			return Convert(val, type, out valid);
		}

		public static object Convert(this string val, DataType type, out bool valid)
		{
			valid = false;
			switch (type)
			{
				case DataType.Bool:
					bool b;
					valid = true;
					if (bool.TryParse(val, out b))
						return b;
					else if (string.IsNullOrEmpty(val) || val == "0")
						return false;
					else
						return true;
				case DataType.Date:
				case DataType.DateTime:
					DateTime d;
					valid = DateTime.TryParseExact(val, DateUtils.DATE_FORMATS, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out d);
					if (valid)
						return d;
					else
						return new DateTime(1900, 1, 1);
				case DataType.Time:
					TimeSpan ts;
					valid = TimeSpan.TryParse(val, out ts);
					return ts;
				case DataType.Dec:
					decimal dc;
					valid = decimal.TryParse(val, out dc);
					return dc;
				case DataType.Int:
					valid = decimal.TryParse(val, out dc);
					return decimal.ToInt32(dc);
				case DataType.GUID:
					Guid g;
					try
					{
						g = new Guid(val);
						valid = true;
					}
					catch (Exception)
					{
						g = Guid.Empty;
					}
					return g;
				default:
					valid = true;
					return val;
			}
		}

		public static Guid CreateGUID(int seq)
		{
			byte[] guidBytes = new byte[16];
			BitConverter.GetBytes(seq).Reverse().ToArray().CopyTo(guidBytes, 12);

			string date = DateTime.Now.ToString("yyyyMMddHHmmssfff");
			long dateLng = long.Parse(date);
			BitConverter.GetBytes(dateLng).Reverse().ToArray().CopyTo(guidBytes, 4);

			Guid guid = new Guid(guidBytes);
			return guid;
		}

		public static T GetProp<T>(this object obj, string prop)
		{
			object value = GetProp(obj, prop);
			if (value == null || !typeof(T).IsAssignableFrom(value.GetType()))
				return default(T);
			return (T)value;
		}

		public static object GetProp(this object obj, string prop)
		{
			object value = null;
			if (obj == null)
				return null;
			if (string.IsNullOrEmpty(prop))
				return obj;

			Type objType = obj.GetType();

			prop = prop.Trim('.', ' ');
			int dotIndex = prop.IndexOf('.');
			if (dotIndex > 0)
			{
				string head = prop.Substring(0, dotIndex);
				string tail = prop.Substring(dotIndex + 1, prop.Length - dotIndex - 1);

				value = GetProp(obj, head);
				value = GetProp(value, tail);
			}
			else
			{
				PropertyInfo pInfo = objType.GetProperty(prop);
				if (pInfo == null)
					return null;
				value = pInfo.GetValue(obj, null);
			}
			return value;
		}

		public static string[] SplitHeadTail(this string text, string separator, char[] trim)
		{
			string[] headTail = new string[2];
			headTail[0] = text;
			headTail[1] = string.Empty;

			if (string.IsNullOrEmpty(text))
				return headTail;

			text = text.Trim(trim);
			int sepIndex = text.IndexOf(separator);

			if (sepIndex > 0)
			{
				headTail[0] = text.Substring(0, sepIndex);
				headTail[1] = text.Substring(sepIndex + separator.Length, text.Length - sepIndex - separator.Length);
			}
			return headTail;
		}

		public static string ToLowerFirstChar(this string text)
		{
			if (text.Length > 1)
				return string.Concat(char.ToLower(text[0]), text.Substring(1));
			else
				return text.ToLower();
		}

		/// <summary>
		/// http://stackoverflow.com/questions/943635/c-arrays-getting-a-sub-array-from-an-existing-array
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="data"></param>
		/// <param name="index"></param>
		/// <param name="length"></param>
		/// <returns></returns>
		public static T[] SubArray<T>(this T[] data, int index, int length)
		{
			T[] result = new T[length];
			Array.Copy(data, index, result, 0, length);
			return result;
		}

		/// <summary>
		/// http://stackoverflow.com/questions/943635/c-arrays-getting-a-sub-array-from-an-existing-array
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="data"></param>
		/// <param name="index"></param>
		/// <param name="length"></param>
		/// <returns></returns>
		public static T[] SubArrayDeepClone<T>(this T[] data, int index, int length)
		{
			if (!typeof(T).IsSerializable)
				throw new InvalidOperationException(string.Format("Type {0} is not serializable", typeof(T).FullName));

			T[] arrCopy = new T[length];
			Array.Copy(data, index, arrCopy, 0, length);

			using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
			{
				var bf = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
				bf.Serialize(ms, arrCopy);
				ms.Position = 0;
				return (T[])bf.Deserialize(ms);
			}
		}

		public static V Maybe<T, V>(this T t, Func<T, V> selector)
			where T : class
			//where V : class
		{
			if (t == null) return default(V);
			return selector(t);
		}

		public static int GetDecimalPoints(string d)
		{
			if(string.IsNullOrEmpty(d) || d.IndexOf(".") < 0)
				return 0;

			return d.Length - d.IndexOf(".") - 1;
		}

		public static void CopyProperties<T>(this T original, T clone) where T : class
		{
			Guard.ArgumentNotNull(original, "original");
			Guard.ArgumentNotNull(clone, "clone");

			var ps = original.GetType().GetProperties();
			foreach (var p in ps)
			{
				p.SetValue(clone, p.GetValue(original, null), null);
			}
		}

		private static MethodInfo _GetMethod(Type type, string methodName, Type[] parameterTypes)
		{
			if (parameterTypes == null)
				return type.GetMethod(methodName);
			else
				return type.GetMethod(methodName, parameterTypes);
		}
	}

	public class ResxUtil : IDisposable
	{
		private CultureInfo _Culture;
		private ResourceManager _ResxManager;

		public ResxUtil(string name, Type type, CultureInfo culture)
		{
			Guard.ArgumentNotNull(name, "name");
			Guard.ArgumentNotNull(type, "type");
			_Culture = culture ?? CultureInfo.CurrentUICulture;

			_ResxManager = new ResourceManager(name, type.Assembly);
		}

		public ResxUtil(string name, Type type)
			: this(name, type, CultureInfo.CurrentUICulture)
		{
		}

		public ResxUtil(string name, string typeQualifiedName, CultureInfo culture)
			: this(name, _GetTypeByName(typeQualifiedName), culture)
		{
		}

		public ResxUtil(string name, string typeQualifiedName)
			: this(name, typeQualifiedName, CultureInfo.CurrentUICulture)
		{
		}

		private static Type _GetTypeByName(string typeQualifiedName)
		{
			return Type.GetType(typeQualifiedName);
		}

		#region IDisposable Members

		public void Dispose()
		{
			Release();
		}

		#endregion

		public void Release()
		{
			_ResxManager.ReleaseAllResources();
		}
	}

	public static class TypeUtil
	{
		public static MethodInfo GetMethod(Type toSearch, string methodName, Type returnType, BindingFlags bindingFlags)
		{
			return Array.Find(
				toSearch.GetMethods(bindingFlags),
					delegate(MethodInfo inf)
					{
						return ((inf.Name == methodName) && (inf.ReturnType == returnType));
					});
		}

		//http://codegoeshere.blogspot.com/2007/05/dynamic-cast-in-c.html
		public static object DynamicCast(this object o, Type typeTo)
		{
			Type ot = o.GetType();
			MethodInfo meth = GetMethod(ot, "op_Implicit", typeTo, BindingFlags.Static | BindingFlags.Public);
			if (meth == null)
			{
				meth = GetMethod(ot, "op_Explicit", typeTo, BindingFlags.Static | BindingFlags.Public);
			}

			if (meth == null) throw new InvalidCastException("Invalid Cast.");

			return meth.Invoke(null, new object[] { o });
		}

		public static T DynamicCast<T>(this object o)
		{
			return (T) DynamicCast(o, typeof(T));
		}
	}

	public class ObjectEqualityComparer : IEqualityComparer<object>
	{

		#region IEqualityComparer<object> Members

		public new bool Equals(object x, object y)
		{
			return Object.ReferenceEquals(x, y);
		}

		public int GetHashCode(object obj)
		{
			if (obj == null)
				return 0;
			return obj.GetHashCode();
		}

		#endregion
	}

	public class ConvertOutput
	{
		public object Value { get; set; }
		public bool Valid { get; set; }
	}
}
