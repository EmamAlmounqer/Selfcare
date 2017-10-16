using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Globalization;

namespace LP.Utilities
{
	public class ParseHexException : Exception
	{
		public byte[] Parsed { get; private set; }
		public string Hex { get; private set; }

		public ParseHexException(string message, Exception innerException, string hex, byte[] parsed)
			: base(message, innerException)
		{
			Parsed = parsed;
			Hex = hex;
		}
	}

	public static class HexUtils
	{
		public static byte[] ParseHex(this string hex)
		{
			byte[] bs = null;
			try
			{
				if (string.IsNullOrEmpty(hex))
					return new byte[0];

				bs = new byte[hex.Length / 2];

				string bHex;
				byte b;
				for (int i = 0, j = 0; i < hex.Length && i + 1 < hex.Length; i += 2, j++)
				{
					bHex = hex.Substring(i, 2);
					byte.TryParse(bHex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b);
					bs[j] = b;
				}
				return bs;
			}
			catch (Exception e)
			{
				throw new ParseHexException("error hex parsing, len: " + hex.Length, e, hex, bs);
			}
		}

		public static string ToHexString(this byte[] bytes)
		{
			if (bytes == null || bytes.Length == 0)
				return string.Empty;
			return ToHexString(bytes, 0, bytes.Length);
		}

		public static string ToHexString(this byte[] bytes, int startIndex, int length)
		{
			if (bytes == null || bytes.Length == 0)
				return string.Empty;
			if (length > bytes.Length)
				throw new ArgumentOutOfRangeException("length");

			StringBuilder bldr = new StringBuilder(length * 2);
			for (int i = startIndex; i < length; i++)
				bldr.Append(bytes[i].ToString("X2"));
			return bldr.ToString();
		}
	}
}
