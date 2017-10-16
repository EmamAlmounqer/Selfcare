using System;
using System.Data;

namespace LP.Core.Utilities.DataAccess
{
    public interface IDAProvider
    {
        void BeginTransaction();
        void CommitTransaction();
        void PrepareCommand(string commandName);
        void AddInputParam(string name, Object value, DbType objType);
        void AddOutputParam(string name, DbType objType, int size);
        void AddOutputParam(string name, DbType objType);
        object GetOutputParamValue(string name);
        int ExecuteNonQuery();
        IDataReader ExecuteReader();
        IDataReader ExecuteReader(CommandBehavior behavior);
        object ExecuteScalar();
        DataSet ExecuteDataSet();

        TColumnType GetColumnValue<TColumnType>(IDataReader reader, string columnName);
        TColumnType GetColumnValue<TColumnType>(IDataReader reader, string columnName, bool throwExpIfDBNull);
        TColumnType GetColumnValue<TColumnType>(IDataReader reader, string columnName, TColumnType valueInCaseOfDBNull);

        TColumnType GetColumnValue<TColumnType>(DataRow row, string columnName);
        TColumnType GetColumnValue<TColumnType>(DataRow row, string columnName, bool throwExpIfDBNull);
        TColumnType GetColumnValue<TColumnType>(DataRow row, string columnName, TColumnType valueInCaseOfDBNull);
    }
}