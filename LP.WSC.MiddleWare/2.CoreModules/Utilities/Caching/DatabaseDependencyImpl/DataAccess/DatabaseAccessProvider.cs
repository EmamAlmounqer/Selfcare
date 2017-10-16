using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LP.Core.Utilities.Caching.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace LP.Core.Utilities.Caching.DatabaseDependencyImpl.DataAccess
{
    public class DatabaseAccessProvider : IDataAccess
    {
        private static string _connectionString = null;

        /// <summary> 
        /// Create a new instance of <see cref="DatabaseAccessProvider" />. 
        /// </summary> 
        public DatabaseAccessProvider()
        {
        }

        /// <summary> 
        /// Returns the updated dependencies since the last synchronization time 
        /// </summary> 
        /// <param name="lastSynchTime">last time a synchronization occured</param> 
        /// <returns>string array of updated dependency keys</returns> 
        /// <remarks>The function as well updates the lastSynchTime parameter</remarks> 
        public string[] GetUpdatedDependencies(ref DateTime lastSynchTime)
        {
            if (_connectionString == null)
            {
                string configValue = CachingConfigurationManager.Settings.Database.ConnectionString;
                if (string.IsNullOrEmpty(configValue))
                {
                    throw new Exception("Caching Database Connection String is not provided in the Caching configuration section");
                }

                _connectionString = configValue;
            }


            List<string> updatedDependencies = new List<string>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // Prepare command 
                SqlCommand cmd = new SqlCommand("GetCacheUpdatedDependencies", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter param = new SqlParameter();
                param.ParameterName = "@LastSynchTime";
                param.IsNullable = true;
                param.DbType = DbType.DateTime;
                param.Direction = ParameterDirection.InputOutput;
                param.Value = lastSynchTime;
                cmd.Parameters.Add(param);

                //Execute the SP 
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataSet data = new DataSet();

                conn.Open();
                adapter.Fill(data);
                conn.Close();

                lastSynchTime = (DateTime)param.Value;
                if ((data.Tables.Count > 0))
                {
                    foreach (DataRow row in data.Tables[0].Rows)
                    {
                        updatedDependencies.Add((string)row[0]);
                    }
                }
            }

            return updatedDependencies.ToArray();
        }
    } 
}
