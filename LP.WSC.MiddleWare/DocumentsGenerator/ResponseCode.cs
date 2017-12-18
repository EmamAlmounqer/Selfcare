using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;

namespace DocumentsGenerator
{
    public enum ResponseCode
    {
        [Description("General Exception.")]
        [EnumAttribute("-1")]
        General_Exception,
        [Description("Completed successfully.")]
        [EnumAttribute("0")]
        Success,
    }

    [Serializable]
    [DataContract]
    public class ResponseResult
    {
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        public bool IsSuccess { get; set; }
        [DataMember]
        public int Code { get; set; }
        public ResponseResult()
        {
            Message = string.Empty;
            Code = 0;
            IsSuccess = false;
        }
    }

    public class ValidationMsg
    {

        public ResponseCodeContant this[ResponseCode code]
        {
            get { return new ResponseCodeContant(code); }
        }

    }

    [Serializable]
    [DataContract]
    public class ResponseCodeContant
    {
        public ResponseResult Result;
        public ResponseCodeContant(ResponseCode Code)
        {
            Result = new ResponseResult();
            string Msg;
            string respCode = Code.GetBankEnum<ResponseCode>();
            Msg = (new Described<ResponseCode>(Code)).ToString();
            Result.Code = int.Parse(respCode);
            if (Result.Code == 0)
                Result.IsSuccess = true;
            Result.Message = Msg;

        }

    }

    public static class Extensions
    {
        public static string GetBankEnum<T>(this T type)
        {
            return GetAttributeValue(type, (EnumAttribute a) => a.Value);
        }
        private static TValue GetAttributeValue<TAttribute, TValue, R>(R type, Func<TAttribute, TValue> selector) where TAttribute : Attribute
        {
            return typeof(R).GetField(type.ToString())
                .GetCustomAttributes(false)
                .OfType<TAttribute>()
                .Select(selector)
                .Single();
        }
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class EnumAttribute : Attribute
    {
        public EnumAttribute(string value)
        {
            this.Value = value;
        }

        public string Value { get; private set; }
    }

    public struct Described<T> where T : struct
    {
        private T _value;
        public Described(T value) { _value = value; }
        /// <summary>
        ///  Get the Description attribute of an item.
        /// </summary>
        /// <returns>The string from the Description attribute.</returns>
        public override string ToString()
        {
            try
            {
                string text = _value.ToString();
                object[] attr = typeof(T).GetField(text).GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attr.Length == 1)
                {
                    text = ((DescriptionAttribute)attr[0]).Description;
                }
                return text;
            }
            catch
            {
                return "";
            }
        }
        public static implicit operator Described<T>(T value)
        {
            return new Described<T>(value);
        }
        public static implicit operator T(Described<T> value)
        {
            return value._value;
        }
    }
}
