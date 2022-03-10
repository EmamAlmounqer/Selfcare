using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace LP.Core.Utilities.Serialization
{
    public class BinarySerializer
    {
        public static string Serialize<T>(T t, out byte[] serializedArray)
        {
            BinaryFormatter formatter = null;
            MemoryStream stream = null;
            try
            {
                formatter = new BinaryFormatter();
                stream = new MemoryStream();

                formatter.Serialize(stream, t);
                serializedArray = new byte[stream.Length];
                serializedArray = stream.ToArray();

                return "";
            }
            catch (Exception e)
            {
                serializedArray = null;
                return e.Message;
            }
            finally
            {
                if (stream != null)
                {
                    stream.Close();
                    stream.Dispose();
                }
            }
        }

        public static string Deserialize<T>(byte[] serializedArray, ref T t)
        {
            MemoryStream stream = null;
            BinaryFormatter formatter = null;
            try
            {
                stream = new MemoryStream(serializedArray);
                formatter = new BinaryFormatter();
                t = (T) formatter.Deserialize(stream);

                return "";
            }
            catch (Exception e)
            {
                return e.Message;
            }
            finally
            {
                if (stream != null)
                {
                    stream.Close();
                    stream.Dispose();
                }
            }
        }
    }
}