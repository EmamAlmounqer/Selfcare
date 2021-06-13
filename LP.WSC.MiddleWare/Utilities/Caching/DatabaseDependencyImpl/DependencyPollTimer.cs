using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LP.Core.Utilities.Caching.DatabaseDependencyImpl.DataAccess;
using LP.Core.Utilities.Caching.Configuration;
using System.Threading;
using LP.Core.Utilities.Logging;

namespace LP.Core.Utilities.Caching.DatabaseDependencyImpl
{
    /// <summary> 
    /// Represents a dependency poll timer. 
    /// </summary> 
    internal sealed class DependencyPollTimer : IDisposable
    {

        private Timer pollTimer;
        private IDataAccess _dataAccessProvider = null;

        /// <summary> 
        /// Start the polling process. 
        /// </summary> 
        public void StartPolling()
        {
            _dataAccessProvider = DataAccessFactory.GetDataAccessProvider();

            int pollCycleInMilliseconds = CachingConfigurationManager.Settings.PollFrequencyInSeconds * 1000;
            if (pollCycleInMilliseconds <= 0)
            {
                throw new Exception("Polling Cycle cannot be less than zero");
            }

            TimerCallback timerDelegate = this.Run;
            pollTimer = new Timer(timerDelegate, null, pollCycleInMilliseconds, pollCycleInMilliseconds);
        }

        /// <summary> 
        /// The function called when the timer polling interval ellapses. 
        /// </summary> 
        /// <param name="stateInfo">State information passed from the timer</param> 
        /// <remarks>This method checks through the data access provider for updated dependencies and notifies the <see cref="DatabaseDependency" /> instance.</remarks> 
        private void Run(object stateInfo)
        {
            try
            {
                // Check first if we have any database dependency objects 
                if (DatabaseDependency.RegisteredDependenciesCount == 0)
                {
                    return;
                }

                // Check if we have any dependency updated... 
                DateTime lastSynchTime = DatabaseDependency.LastSynchTime;
                string[] updatedDependencies = _dataAccessProvider.GetUpdatedDependencies(ref lastSynchTime);

                DatabaseDependency.MarkAsExpired(ref updatedDependencies, lastSynchTime);
            }
            catch (Exception ex)
            {
                LPLogger.Error("Error occured while pulling dependency data from data source, error details: " + Environment.NewLine + ex.ToString());
            }
        }

        /// <summary> 
        /// Stop the polling process. 
        /// </summary> 
        public void StopPolling()
        {
            if (pollTimer == null)
            {
                throw new InvalidOperationException("Invalid Polling Stop Operation");
            }

            pollTimer.Dispose();
            pollTimer = null;
        }

        public void Dispose()
        {
            if (pollTimer != null)
            {
                pollTimer.Dispose();
            }
        }
    } 
}
