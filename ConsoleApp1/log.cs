using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    using System.Collections.Concurrent;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    public static class Logger
    {
        private static readonly BlockingCollection<string> LogQueue = new BlockingCollection<string>();
        private static readonly string DesktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        private static readonly string FilePath = Path.Combine(DesktopPath, "output.txt");

        static Logger()
        {
            // Start the background log writer task
            Task.Run(async () =>
            {
                while (!LogQueue.IsCompleted)
                {
                    if (LogQueue.TryTake(out var log, Timeout.Infinite))
                    {
                        try
                        {
                            await WriteToFileAsync(FilePath, log);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Failed to write log: {ex.Message}");
                        }
                    }
                }
            });
        }

        public static void Log(string message)
        {
            LogQueue.Add(message + Environment.NewLine);
        }

        public static void Shutdown()
        {
            LogQueue.CompleteAdding();
        }

        private static async Task WriteToFileAsync(string filePath, string content)
        {
            await Task.Run(() =>
            {
                lock (filePath) // Ensure thread safety at the file level
                {
                    using (var writer = new StreamWriter(filePath, true)) // Append mode
                    {
                        writer.Write(content);
                    }
                }
            });
        }
    }
}
