using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace LP.Core.Utilities.DataAccess
{
    public class DAProvider<TDataSource> : IDAProvider, IDisposable
    {
        private static readonly Dictionary<string, DataCommandInfo> _dataCommandInfoCollection = null;

        public static readonly string ConnectionString;
        public static readonly string DatabaseProviderParameterPrefix = string.Empty;

        private static DbProviderFactory _dbProviderFactory = null;

        private DbCommand _command;
        private DbConnection _connection;
        private DbTransaction _transaction = null;

        static DAProvider()
        {
            ConfigDataSource configDataSource = DataConfigurationManager.DataSources[typeof(TDataSource).Name];

            DatabaseProviderParameterPrefix = configDataSource.ProviderParameterPrefix;

            _dataCommandInfoCollection = new Dictionary<string, DataCommandInfo>(configDataSource.DataCommands.Count);
            foreach (ConfigDataCommandInfo configDataCommandInfo in configDataSource.DataCommands)
            {
                CommandType dataCommandType =
                    (CommandType)
                    Enum.Parse(typeof(CommandType), configDataCommandInfo.CommandType);

                string dataCommandText = configDataCommandInfo.CommandText;
                if (dataCommandType == CommandType.Text)
                {
                    dataCommandText = dataCommandText.Replace(":", DatabaseProviderParameterPrefix);
                }

                _dataCommandInfoCollection.Add(configDataCommandInfo.Name,
                                               new DataCommandInfo(dataCommandType, dataCommandText));
            }

            ConnectionString = configDataSource.ConnectionString;
            _dbProviderFactory = DbProviderFactories.GetFactory(configDataSource.ProviderName);
        }

        public DAProvider()
        {
            _connection = _dbProviderFactory.CreateConnection();
            _connection.ConnectionString = ConnectionString;
            _connection.Open();
        }

        #region IDAProvider Members

        public void BeginTransaction()
        {
            _transaction = _connection.BeginTransaction();
        }

        public void CommitTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Commit();
            }
        }

        public void PrepareCommand(string commandName)
        {
            DataCommandInfo dataCommandInfo = _dataCommandInfoCollection[commandName];

            if (_command == null)
            {
                _command = _dbProviderFactory.CreateCommand();
                _command.Connection = _connection;
            }
            else
            {
                _command.Parameters.Clear();
            }

            _command.CommandText = dataCommandInfo.DataCommandText;
            _command.CommandType = dataCommandInfo.DataCommandType;

            if (_transaction != null)
            {
                _command.Transaction = _transaction;
            }
        }

        public void AddInputParam(string name, Object value, DbType objType)
        {
            if (objType == DbType.DateTime && ((DateTime)value) == DateTime.MinValue)
                value = DBNull.Value;
            if (objType == DbType.String && string.IsNullOrEmpty((string)value))
                value = DBNull.Value;

            DbParameter param = _dbProviderFactory.CreateParameter();
            param.ParameterName = name;
            param.DbType = objType;
            param.Direction = ParameterDirection.Input;
            param.Value = value;

            _command.Parameters.Add(param);
        }

        public void AddOutputParam(string name, DbType objType, int size)
        {
            DbParameter param = _dbProviderFactory.CreateParameter();
            param.ParameterName = name;
            param.DbType = objType;
            param.Direction = ParameterDirection.Output;
            param.Size = size;

            _command.Parameters.Add(param);
        }

        public void AddOutputParam(string name, DbType objType)
        {
            DbParameter param = _dbProviderFactory.CreateParameter();
            param.ParameterName = name;
            param.DbType = objType;
            param.Direction = ParameterDirection.Output;

            _command.Parameters.Add(param);
        }

        public object GetOutputParamValue(string name)
        {
            return ((IDbDataParameter)_command.Parameters[name]).Value;
        }

        public int ExecuteNonQuery()
        {
            return _command.ExecuteNonQuery();
        }

        public IDataReader ExecuteReader()
        {
            //Added By MAF to retry execution in case of SQL exception as we received several cases regarding the deadlock
            //so as something temporary re-execute the query for 3 times
            int retriesCount = 0;
            bool isSuccessfulExecution = false;
            IDataReader reader = null;

            while (!isSuccessfulExecution && retriesCount < 3)
            {
                try
                {
                    reader = _command.ExecuteReader();
                    isSuccessfulExecution = true;
                }
                catch
                {
                    retriesCount += 1;
                    if (retriesCount == 3)
                    {
                        throw;
                    }
                }
            }

            return reader;
        }

        public IDataReader ExecuteReader(CommandBehavior behavior)
        {
            return _command.ExecuteReader(behavior);
        }

        public object ExecuteScalar()
        {
            return _command.ExecuteScalar();
        }

        public DataSet ExecuteDataSet()
        {
            DbDataAdapter dataAdapter = _dbProviderFactory.CreateDataAdapter();
            dataAdapter.SelectCommand = _command;
            DataSet dataSet = new DataSet();

            //Added By MAF to retry execution in case of SQL exception as we received several cases regarding the deadlock
            //so as something temporary re-execute the query for 3 times
            int retriesCount = 0;
            bool isSuccessfulExecution = false;
            while (!isSuccessfulExecution && retriesCount < 3)
            {
                try
                {
                    dataAdapter.Fill(dataSet);
                    isSuccessfulExecution = true;
                }
                catch
                {
                    retriesCount += 1;
                    if (retriesCount == 3)
                    {
                        throw;
                    }
                }
            }

            return dataSet;
        }

        public TColumnType GetColumnValue<TColumnType>(IDataReader reader, string columnName)
        {
            return GetReaderColumnValue<TColumnType>(reader, columnName, default(TColumnType), true);
        }

        public TColumnType GetColumnValue<TColumnType>(IDataReader reader, string columnName, bool throwExpIfDBNull)
        {
            return GetReaderColumnValue<TColumnType>(reader, columnName, default(TColumnType), throwExpIfDBNull);
        }

        public TColumnType GetColumnValue<TColumnType>(IDataReader reader, string columnName, TColumnType valueInCaseOfDBNull)
        {
            return GetReaderColumnValue<TColumnType>(reader, columnName, valueInCaseOfDBNull, false);
        }

        public TColumnType GetColumnValue<TColumnType>(DataRow row, string columnName)
        {
            return GetDataRowColumnValue<TColumnType>(row, columnName, default(TColumnType), true);
        }

        public TColumnType GetColumnValue<TColumnType>(DataRow row, string columnName, bool throwExpIfDBNull)
        {
            return GetDataRowColumnValue<TColumnType>(row, columnName, default(TColumnType), throwExpIfDBNull);
        }

        public TColumnType GetColumnValue<TColumnType>(DataRow row, string columnName, TColumnType valueInCaseOfDBNull)
        {
            return GetDataRowColumnValue<TColumnType>(row, columnName, valueInCaseOfDBNull, false);
        }

        public ConnectionState CurrentConnectionState()
        {
            return _connection.State;
        }

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
            if (_transaction != null)
            {
                _transaction.Dispose();
            }
            if (_connection != null)
            {
                _connection.Close();
                _connection.Dispose();
            }
        }

        #endregion

        #region Private Members

        private static TColumnType GetReaderColumnValue<TColumnType>(IDataReader reader, string columnName, TColumnType valueInCaseOfDBNull, bool throwExpIfDBNull)
        {
            string errMsg = "Error from DAProvider.GetReaderColumnValue, Column Type : " + typeof(TColumnType).ToString() + " Additional Info : {0}.";
            try
            {
                if (reader != null && !string.IsNullOrEmpty(columnName))
                {
                    int columnIndex = -1;
                    try
                    {
                        columnIndex = reader.GetOrdinal(columnName);
                    }
                    catch (IndexOutOfRangeException) { }

                    TColumnType retValue;
                    if (columnIndex != -1 && !reader.IsDBNull(columnIndex))
                    {
                        retValue = (TColumnType)reader.GetValue(columnIndex);
                    }
                    else
                    {
                        if (throwExpIfDBNull)
                        {
                            throw new DataException(string.Format(errMsg, "DBNull found while reading " + columnName));
                        }
                        else
                        {
                            retValue = valueInCaseOfDBNull;
                        }
                    }
                    return retValue;
                }
                else
                {
                    throw new DataException(string.Format(errMsg, "DataReader object is null or ColumnName is null or empty."));
                }
            }
            catch (Exception ex)
            {
                throw new DataException(string.Format(errMsg, "Error while reading column " + columnName), ex);
            }
        }

        private static TColumnType GetDataRowColumnValue<TColumnType>(DataRow row, string columnName, TColumnType valueInCaseOfDBNull, bool throwExpIfDBNull)
        {
            string errMsg = "Error from DAProvider.GetDataRowColumnValue, Column Type : " + typeof(TColumnType).ToString() + " Additional Info : {0}.";
            try
            {
                if (row != null && !string.IsNullOrEmpty(columnName))
                {
                    TColumnType retValue;
                    if (row.Table.Columns.Contains(columnName) && !row.IsNull(columnName))
                    {
                        retValue = (TColumnType)row[columnName];
                    }
                    else
                    {
                        if (throwExpIfDBNull)
                        {
                            throw new DataException(string.Format(errMsg, "DBNull found while reading " + columnName));
                        }
                        else
                        {
                            retValue = valueInCaseOfDBNull;
                        }
                    }
                    return retValue;
                }
                else
                {
                    throw new DataException(string.Format(errMsg, "DataRow object is null or ColumnName is null or empty."));
                }
            }
            catch (Exception ex)
            {
                throw new DataException(string.Format(errMsg, "Error while reading column " + columnName), ex);
            }
        }
        #endregion
    }
}