using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LP.Utilities
{
	public static class BinaryUtils
	{
		public static string GetString(this Encoding encoding, byte[] bytes, bool removeBom)
		{
			if (encoding == Encoding.Unicode)
				return _GetString(encoding, bytes, TextUtils.BOM_UTF16_LE);
			else if (encoding == Encoding.UTF32)
				return _GetString(encoding, bytes, TextUtils.BOM_UTF32_LE);
			else if (encoding == Encoding.UTF7)
				return _GetString(encoding, bytes, TextUtils.BOM_UTF7);
			else if (encoding == Encoding.UTF8)
				return _GetString(encoding, bytes, TextUtils.BOM_UTF8);
			else if (encoding == Encoding.BigEndianUnicode)
				return _GetString(encoding, bytes, TextUtils.BOM_UTF16_BE);

			return encoding.GetString(bytes);
		}

		private static string _GetString(Encoding encoding, byte[] bytes, byte[] bom)
		{
			if (bytes.Length >= bom.Length && bytes.Compare(bom, false) == 0)
				return encoding.GetString(bytes, bom.Length, bytes.Length - bom.Length);
			return encoding.GetString(bytes);
		}

		public static int Compare(this byte[] b1, byte[] b2, bool sameLen)
		{
			if (b1 == null && b2 == null)
				return 0;
			if (b1 == null)
				return -1;
			if (b2 == null)
				return 1;

			int len = b1.Length;
			if (len > b2.Length)
				len = b2.Length;

			for (int i = 0; i < len; i++)
			{
				if (b1[i] == b2[i])
					continue;
				if (b1[i] > b2[i])
					return 1;
				else
					return -1;
			}
			if (!sameLen)
				return 0;
			return b1.Length.CompareTo(b2.Length);
		}
	}
}
