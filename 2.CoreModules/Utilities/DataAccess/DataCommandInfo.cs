using System.Data;

namespace LP.Core.Utilities.DataAccess
{
    public class DataCommandInfo
    {
        private string _dataCommandText;
        private CommandType _dataCommandType;

        public DataCommandInfo(CommandType dataCommandType, string dataCommandText)
        {
            _dataCommandType = dataCommandType;
            _dataCommandText = dataCommandText;
        }

        public CommandType DataCommandType
        {
            get { return _dataCommandType; }
            set { _dataCommandType = value; }
        }

        public string DataCommandText
        {
            get { return _dataCommandText; }
            set { _dataCommandText = value; }
        }
    }
}