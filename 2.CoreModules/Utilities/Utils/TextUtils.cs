using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.IO;
using System.Text.RegularExpressions;
using System.Globalization;

namespace LP.Utilities
{
	public static class TextUtils
	{
		public static readonly byte[] BOM_UTF7 = new byte[] { 0x2B, 0x2F, 0x76 };
		public static readonly byte[] BOM_UTF8 = new byte[] { 0xEF, 0xBB, 0xBF };
		public static readonly byte[] BOM_UTF16_BE = new byte[] { 0xFE, 0xFF };
		public static readonly byte[] BOM_UTF16_LE = new byte[] { 0xFF, 0xFE };
		public static readonly byte[] BOM_UTF32_BE = new byte[] { 0x00, 0x00, 0xFF, 0xFE };
		public static readonly byte[] BOM_UTF32_LE = new byte[] { 0xFF, 0xFE, 0x00, 0x00 };

		public static readonly Regex ENGLISH_TEXT_REGEX = new Regex("^([\u0000-\u00FF]*){1}");
		public static readonly Regex  DIGITS_REGEX = new Regex("(\\d*)");

		public static Stream ToStream(this string text, Encoding encoding)
		{
			byte[] bytes = encoding.GetBytes(text);
			MemoryStream memStream = new MemoryStream(bytes);
			return memStream;
		}

		public static Int64 HexToNo(this string hex)
		{
			long no;
			if (hex == null)
			{
				return 0L;
			}
			long.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out no);
			return no;
		}

		public static int ExtractFirstNumber(this string text)
		{
			int i = 0;
			var match = DIGITS_REGEX.Match(text);
			if (match != null && match.Captures.Count > 0)
				int.TryParse(match.Captures[0].Value, out i);
			return i;
		}

		public static string HexToStr(this string hex, Encoding encoding)
		{
			if (hex == null)
			{
				return null;
			}

			byte[] b = new byte[hex.Length / 2];
			int i = 0;

			for (int j = 0; i < hex.Length; j++)
			{
				string hexByte = hex.Substring(i, 2);
				b[j] = byte.Parse(hexByte, NumberStyles.HexNumber);
				i += 2;
			}
			return encoding.GetString(b);
		}

		public static string ToHex(this int? no, int length)
		{
			if (no.HasValue)
			{
				return null;
			}
			if (length <= 0)
			{
				length = 10;
			}
			return no.Value.ToString("X2").PadLeft(length, '0');
		}

		public static bool IsEnglish(this string text)
		{
			lock (ENGLISH_TEXT_REGEX)
			{
				return ENGLISH_TEXT_REGEX.IsMatch(text);
			}
		}

		/// <summary>
		/// http://en.wikipedia.org/wiki/Byte_order_mark
		/// </summary>
		/// <param name="?"></param>
		/// <returns></returns>
		public static string RemoveBom(string data, Encoding encoding)
		{
			return encoding.GetString(RemoveBom(encoding.GetBytes(data), encoding));
		}

		/// <summary>
		/// http://en.wikipedia.org/wiki/Byte_order_mark
		/// </summary>
		/// <param name="?"></param>
		/// <returns></returns>
		public static byte[] RemoveBom(byte[] data, Encoding encoding)
		{
			byte[] bom = null;

			if (encoding == Encoding.UTF32)
			{
				if (data.Compare(BOM_UTF32_LE, false) == 0)
					bom = BOM_UTF32_LE;
			}
			else if (encoding == Encoding.Unicode)
			{
				if (data.Compare(BOM_UTF16_LE, false) == 0)
					bom = BOM_UTF16_LE;
			}
			else if (encoding == Encoding.BigEndianUnicode)
			{
				if (data.Compare(BOM_UTF16_BE, false) == 0)
					bom = BOM_UTF16_BE;
			}
			else if (encoding == Encoding.UTF8)
			{
				if (data.Compare(BOM_UTF8, false) == 0)
					bom = BOM_UTF8;
			}
			else if (encoding == Encoding.UTF7)
			{
				if (data.Compare(BOM_UTF7, false) == 0)
					bom = BOM_UTF7;
			}
			else
				return data;

			if (bom == null)
				return data;

			byte[] result = new byte[data.Length - bom.Length];
			Array.Copy(data, bom.Length, result, 0, result.Length);
			return result;
		}

		public static byte[] GetBom(byte[] data, Encoding encoding)
		{
			byte[] bom = null;

			if (encoding == Encoding.UTF32)
			{
				if (data.Compare(BOM_UTF32_LE, false) == 0)
					bom = BOM_UTF32_LE;
			}
			else if (encoding == Encoding.Unicode)
			{
				if (data.Compare(BOM_UTF16_LE, false) == 0)
					bom = BOM_UTF16_LE;
			}
			else if (encoding == Encoding.BigEndianUnicode)
			{
				if (data.Compare(BOM_UTF16_BE, false) == 0)
					bom = BOM_UTF16_BE;
			}
			else if (encoding == Encoding.UTF8)
			{
				if (data.Compare(BOM_UTF8, false) == 0)
					bom = BOM_UTF8;
			}
			else if (encoding == Encoding.UTF7)
			{
				if (data.Compare(BOM_UTF7, false) == 0)
					bom = BOM_UTF7;
			}

			return bom ?? new byte[0];
		}


		public static byte[] RemoveBom(byte[] data)
		{
			byte[] bom = null;

			if (data.Compare(BOM_UTF32_LE, false) == 0)
				bom = BOM_UTF32_LE;

			else if (data.Compare(BOM_UTF16_LE, false) == 0)
				bom = BOM_UTF16_LE;

			else if (data.Compare(BOM_UTF16_BE, false) == 0)
				bom = BOM_UTF16_BE;

			else if (data.Compare(BOM_UTF8, false) == 0)
				bom = BOM_UTF8;

			else if (data.Compare(BOM_UTF7, false) == 0)
				bom = BOM_UTF7;

			else
				return data;

			byte[] result = new byte[data.Length - bom.Length];
			Array.Copy(data, bom.Length, result, 0, result.Length);
			return result;
		}

		public static string ReplaceTrim(this string text, string separator, List<char> trim, Dictionary<char, string> replace)
		{
			string textout = text;

			try
			{
				if (string.IsNullOrEmpty(text))
					return text;

				StringBuilder bldr = new StringBuilder();
				string val;

				if (trim != null)
					textout = textout.Trim(trim.ToArray());

				if (replace != null)
				{
					foreach (char c in text)
					{
						if (replace.TryGetValue(c, out val))
							bldr.Append(val);
						else
							bldr.Append(c);
					}
					textout = bldr.ToString();
				}

				if (separator != null)
				{
					string[] parts = textout.Split(new string[] { separator }, StringSplitOptions.RemoveEmptyEntries);
					textout = string.Join(separator, parts);
				}
			}
			catch (Exception)
			{
				return textout;
			}
			return textout;
		}
	}
}
