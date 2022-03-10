using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace LP.Core.Utilities.IO
{
    [Serializable]
    public class LPFileInfo
    {
        private string _fileName;
        private byte[] _fileBytes;
        private FileStream _fileStream;
        private string[] _allLines;
        private string _allText;

        public LPFileReadMode FileReadMode { get; private set; }

        public LPFileInfo(LPFileReadMode fileReadMode)
        {
            FileReadMode = fileReadMode;
        }

        public string FileName
        {
            get { return _fileName; }
            set { _fileName = value; }
        }

        public byte[] FileBytes
        {
            get
            {
                CheckFileReadMode(LPFileReadMode.ReadFileBytes);
                return _fileBytes;
            }
            set { _fileBytes = value; }
        }

        public FileStream FileStream
        {
            get
            {
                CheckFileReadMode(LPFileReadMode.ReadFileStream);
                return _fileStream;
            }
            set { _fileStream = value; }
        }

        public string[] AllLines
        {
            get
            {
                CheckFileReadMode(LPFileReadMode.ReadAllLines);
                return _allLines;
            }
            set { _allLines = value; }
        }

        public string AllText
        {
            get
            {
                CheckFileReadMode(LPFileReadMode.ReadAllText);
                return _allText;
            }
            set { _allText = value; }
        }

        private void CheckFileReadMode(LPFileReadMode condition)
        {
            if ((FileReadMode & condition) == 0)
            {
                throw new Exception("Invalid File Read Mode");
            }
        }
    }

    [Flags, Serializable]
    public enum LPFileReadMode
    {
        ReadFileNameOnly = 0x0000,
        ReadFileBytes = 0x00001,
        ReadFileStream = 0x00002,
        ReadAllLines = 0x00004,
        ReadAllText = 0x00010,
        All = ReadFileNameOnly | ReadFileBytes | ReadFileStream | ReadAllLines | ReadAllText
    }
    [Flags, Serializable]
    public enum LPFileWatcherType
    {
        FTP = 1,
        Windows = 2,
        SFTP = 3
    }
}