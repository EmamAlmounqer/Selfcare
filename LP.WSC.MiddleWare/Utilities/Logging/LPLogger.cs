using System;
using System.Diagnostics;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Logging;
using System.IO;
using System.Xml;
using System.Runtime.Serialization;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace LP.Core.Utilities.Logging
{
    public abstract class LPLogger
    {
        private const string DebugCategory = "Debug";
        private const string ErrorCategory = "Error";
        private const string InformationCategory = "Information";
        private const string VerboseCategory = "Verbose";
        private const string WarningCategory = "Warning";
        private const string SevereErrorCategory = "SevereError";

        public static void Debug(string message)
        {
            LogEntry entry = new LogEntry();
            entry.EventId = 2000;
            entry.Message = message;
            entry.Categories.Add(DebugCategory);
            entry.Priority = 5;
            entry.Severity = TraceEventType.Verbose;
            Logger.Write(entry);
        }

        public static void Verbose(string message)
        {
            LogEntry entry = new LogEntry();
            entry.EventId = 2000;
            entry.Message = message;
            entry.Categories.Add(VerboseCategory);
            entry.Priority = 4;
            entry.Severity = TraceEventType.Verbose;
            Logger.Write(entry);
        }

        public static void Information(string message)
        {
            LogEntry entry = new LogEntry();
            entry.EventId = 2000;
            entry.Message = message;
            entry.Categories.Add(InformationCategory);
            entry.Priority = 3;
            entry.Severity = TraceEventType.Information;
            Logger.Write(entry);
        }

        public static void Warning(string message)
        {
            LogEntry entry = new LogEntry();
            entry.EventId = 2000;
            entry.Message = message;
            entry.Categories.Add(WarningCategory);
            entry.Priority = 2;
            entry.Severity = TraceEventType.Warning;
            Logger.Write(entry);
        }

        public static void Error(string message)
        {
            LogEntry entry = new LogEntry();
            entry.EventId = 2000;
            entry.Message = message;
            entry.Categories.Add(ErrorCategory);
            entry.Priority = 1;
            entry.Severity = TraceEventType.Error;
            Logger.Write(entry);
        }
        private static string BuildErrorMessageFromException(Exception exception)
        {
            StringBuilder excpetionMessage = new StringBuilder();
            excpetionMessage.Append(exception.Message);
            excpetionMessage.Append(Environment.NewLine);

            Exception tempException = exception;
            while (tempException != null)
            {
                excpetionMessage.Append(tempException.ToString());
                excpetionMessage.Append(Environment.NewLine);
                excpetionMessage.Append("           ## Inner Exception ##       ");
                tempException = tempException.InnerException;
            }

            excpetionMessage.Append(Environment.NewLine);
            excpetionMessage.Append("           ##    StackTrace   ##       ");
            excpetionMessage.Append(Environment.NewLine);
            excpetionMessage.Append(exception.StackTrace);
            return excpetionMessage.ToString();
        }
        public static void Error(Exception exception)
        {
            Error(BuildErrorMessageFromException(exception));
        }
        public static void SevereError(string message)
        {
            LogEntry entry = new LogEntry();
            entry.EventId = 2000;
            entry.Message = message;
            entry.Categories.Add(SevereErrorCategory);
            entry.Priority = 1;
            entry.Severity = TraceEventType.Critical;
            Logger.Write(entry);
        }
        public static void SevereError(Exception exception)
        {
            SevereError(BuildErrorMessageFromException(exception));
        }
        public enum SerializerType
        {
            DataContractSerializer = 1,
            XMLSerializer = 2
        }
        public static void Verbose(object objSerilizableObject,SerializerType type = SerializerType.DataContractSerializer)
        {
            string XMLSerialization = "Object Of Type \"" + objSerilizableObject.GetType().ToString() + "\" is not serilizable!!!";
            try
            {
                if (type == SerializerType.XMLSerializer)
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(objSerilizableObject.GetType());
                    StringWriter objStringWriter = new StringWriter();
                    XmlWriter writer = XmlWriter.Create(objStringWriter);
                    xmlSerializer.Serialize(writer, objSerilizableObject);
                    XMLSerialization = objStringWriter.ToString(); 
                }
                else
                {
                    using (MemoryStream stream = new MemoryStream())
                    {
                        SharedTypeResolver sharedTypeResolver = new SharedTypeResolver();
                        DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(Dictionary<string, object>), null, Int32.MaxValue, false, false, null, sharedTypeResolver);
                        dataContractSerializer.WriteObject(stream, objSerilizableObject);
                        stream.Position = 0;
                        using (StreamReader reader = new StreamReader(stream))
                        {
                            XMLSerialization = reader.ReadToEnd();
                        }
                    }
                }
            }
            catch
            { }

            LogEntry entry = new LogEntry();
            entry.EventId = 2000;
            entry.Message = XMLSerialization;
            entry.Categories.Add(VerboseCategory);
            entry.Priority = 3;
            entry.Severity = TraceEventType.Verbose;
            Logger.Write(entry);
        }
        private class SharedTypeResolver : DataContractResolver
        {
            public override bool TryResolveType(Type dataContractType, Type declaredType, DataContractResolver knownTypeResolver, out XmlDictionaryString typeName, out XmlDictionaryString typeNamespace)
            {
                if (!knownTypeResolver.TryResolveType(dataContractType, declaredType, null, out typeName, out typeNamespace))
                {
                    XmlDictionary dictionary = new XmlDictionary();
                    typeName = dictionary.Add(dataContractType.FullName);
                    typeNamespace = dictionary.Add(dataContractType.Assembly.FullName);
                }

                return true;
            }

            public override Type ResolveName(string typeName, string typeNamespace, Type declaredType, DataContractResolver knownTypeResolver)
            {
                return knownTypeResolver.ResolveName(typeName, typeNamespace, declaredType, null) ?? Type.GetType(typeName + ", " + typeNamespace);
            }
        }

    }
}