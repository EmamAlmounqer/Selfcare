using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using LP.Core.Utilities.Logging;

namespace LP.Core.Utilities.ServiceCluster
{
    public class ServiceClusterHelper
    {
        private string _connectionString = null;
        private string _currentGroupName = string.Empty;
        private ServiceClusterInfo _serviceClusterInfo = null;
        private string _hostIP = string.Empty;

        public ServiceClusterHelper(string connectionString, string currentGroupName)
        {
            _connectionString = connectionString;
            _currentGroupName = currentGroupName;
            _hostIP = GetHostIP();
            LoadServiceClusterInfo();

            if (_serviceClusterInfo == null)
            {
                LPLogger.Information("hostIP is " + _hostIP);
                throw new Exception("Failed to initialize ServiceClusterHelper!");
            }

            if (_serviceClusterInfo.ExecutionIntervalInHours < 2)
            {
                throw new Exception("Execution Interval in Hours should be 2 hours or more!");
            }
        }

        public TimeSpan GetServiceDueDelay()
        {
            int serviceStartingHour = _serviceClusterInfo.GroupStartHour;
            DateTime dueTime = _serviceClusterInfo.ServerTime;
            if (dueTime.Hour < serviceStartingHour)
            {
                dueTime = dueTime.AddHours(serviceStartingHour - dueTime.Hour);
            }
            else
            {
                dueTime = dueTime.AddHours(Math.Abs(_serviceClusterInfo.ExecutionIntervalInHours - (dueTime.Hour - serviceStartingHour)));
            }
            
            dueTime = dueTime.AddMinutes(-dueTime.Minute);
            
            if (_serviceClusterInfo.IsMaster)
            {
                return dueTime.Subtract(_serviceClusterInfo.ServerTime);
            }
            else
            {
                dueTime = dueTime.AddHours(1);
                return dueTime.Subtract(_serviceClusterInfo.ServerTime);
            }
        }

        public TimeSpan GetServiceExecutionInterval()
        {
            return TimeSpan.FromHours(_serviceClusterInfo.ExecutionIntervalInHours);
        }

        public bool ShouldExecute()
        {
            try
            {
                if (_serviceClusterInfo.IsMaster)
                {
                    if (UpdateServiceLastAliveDate())
                    {
                        return true;
                    }
                }

                DateTime serverDate;
                DateTime masterLastAliveDate = MasterLastAliveDate(out serverDate);
                if (masterLastAliveDate.AddHours(_serviceClusterInfo.ExecutionIntervalInHours - 1) < serverDate)
                {
                    if (UpdateServiceLastAliveDate())
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
            }

            return false;
        }

        private DateTime MasterLastAliveDate(out DateTime serverDate)
        {
            DateTime masterLastAliveDate = DateTime.Now;
            serverDate = DateTime.Now;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    // Prepare command 
                    SqlCommand cmd = new SqlCommand("GetServiceClusterGroupMasterLastAliveDate", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter param = new SqlParameter();
                    param.ParameterName = "@GroupName";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = _currentGroupName;
                    cmd.Parameters.Add(param);

                    //Execute the SP 
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            masterLastAliveDate = (DateTime)reader["ServiceLastAliveDate"];
                            serverDate = (DateTime)reader["ServerTime"];
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
            }

            return masterLastAliveDate;
        }

        private void LoadServiceClusterInfo()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // Prepare command 
                SqlCommand cmd = new SqlCommand("GetServiceClusterInfo", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param = new SqlParameter();
                param.ParameterName = "@GroupName";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = _currentGroupName;
                cmd.Parameters.Add(param);

                SqlParameter param2 = new SqlParameter();
                param2.ParameterName = "@ServiceIP";
                param2.DbType = DbType.String;
                param2.Direction = ParameterDirection.Input;
                param2.Value = _hostIP;
                cmd.Parameters.Add(param2);

                //Execute the SP 
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        _serviceClusterInfo = new ServiceClusterInfo();
                        _serviceClusterInfo.GroupName = (string)reader["GroupName"];
                        _serviceClusterInfo.IsMaster = (bool)reader["IsMaster"];
                        _serviceClusterInfo.GroupStartHour = (int)reader["GroupStartHour"];
                        _serviceClusterInfo.ServerTime = (DateTime)reader["ServerTime"];
                        _serviceClusterInfo.ExecutionIntervalInHours = (int)reader["ExecutionIntervalInHours"];
                    }
                }
                conn.Close();
            }
        }

        private bool UpdateServiceLastAliveDate()
        {
            bool success = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    // Prepare command 
                    SqlCommand cmd = new SqlCommand("UpdateServiceLastAliveDate", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter param = new SqlParameter();
                    param.ParameterName = "@GroupName";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = _currentGroupName;
                    cmd.Parameters.Add(param);

                    SqlParameter param2 = new SqlParameter();
                    param2.ParameterName = "@ServiceIP";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = _hostIP;
                    cmd.Parameters.Add(param2);

                    //Execute the SP 
                    conn.Open();
                    success = cmd.ExecuteNonQuery() == 0 ? false : true; ;
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
            }

            return success;
        }

        private string GetHostIP()
        {
            IPAddress ipAddress = Dns.GetHostEntry(Dns.GetHostName()).AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
            return ipAddress != null ? ipAddress.ToString() : string.Empty;
        }

        private class ServiceClusterInfo
        {
            public string GroupName;
            public bool IsMaster;
            public int GroupStartHour;
            public int ExecutionIntervalInHours;
            public DateTime ServerTime;
        }
    }

}
