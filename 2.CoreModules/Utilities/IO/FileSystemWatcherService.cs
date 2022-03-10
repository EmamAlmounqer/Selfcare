using LP.Core.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using System.Configuration;
using System.Reflection;

namespace LP.Core.Utilities.IO
{
    abstract public class FileSystemWatcherService
    {
        protected volatile bool _isShuttingdown = false;
        private int _shutdownGracePeriodInMilliseconds = 1000;
        private int _idleTimeWaitPeriodInMilliseconds = 2000;

        private List<Task> _runningTasks = null;
        private object _runningTasksLock = new object();
        private int _maxConcurrentTasks = 1;

        private Thread _mainThread = null;

        private Timer _periodicTimer = null;

        private FileWatcherBase _fileWatcher = null;
        private LPFileReadMode _fileReadMode = LPFileReadMode.ReadFileNameOnly;

        private int _periodicCheckPeriodInMilliseconds = 0;

        /// <summary>
        /// change the idle Time Wait Period In Milliseconds
        /// </summary>
        protected int idleTimeWaitPeriodInMilliseconds
        {
            get { return _idleTimeWaitPeriodInMilliseconds; }
            set { _idleTimeWaitPeriodInMilliseconds = value; }
        }
        /// <summary>
        /// Event that is fired when the Service has shutdown gracefully
        /// </summary>
        public ManualResetEventSlim ShutdownCompletedEvent { get; private set; }

        /// <summary>
        /// This is the name of the Service in the configuration section FileSystemWatcherServiceConfiguration\Services\Service{name}
        /// </summary>
        abstract protected string ServiceConfigurationName { get; }
        /// <summary>
        /// This is the first method to be called from this class, and it is called only once 
        /// Class initialization code goes here
        /// </summary>
        abstract protected void Initialize();
        /// <summary>
        /// This is the last method to be called from this class to shutdown, and it is called only once 
        /// Class deinitialization and cleanup code goes here
        /// This method should return as soon as possible, no lenghty operations should go here
        /// </summary>
        abstract protected void Deinitialize();
        /// <summary>
        /// This method is called once for each file found in the watched directory
        /// Will be called for the first time after Initialize() when a new file is in the watched directory
        /// This method runs within a transaction (TransactionScope)
        /// If the MaxConcurrentRequests is configured to more than 1; this method should be re-entrant (thread safe) since it might be executed more than once in parallel
        /// Sample Code: 
        /// <code>
        /// // Process the file..
        /// 
        /// // You can throw BadFileException and FileAbortException during processing if a situation calls for this..
        /// bool badFile = false, abortFile = false;
        /// if (badFile)
        /// {
        ///     throw new LP.Core.Utilities.IO.BadFileException("Why is the file bad?", lpFileInfo.FileName);
        /// }
        /// if (abortFile)
        /// {
        ///     throw new LP.Core.Utilities.IO.FileAbortException("Why the file was aborted?", lpFileInfo.FileName);
        /// }
        /// 
        /// // Catch only the exceptions that you can process, then rethrow: 
        /// //      * BadFileException: file will be marked as bad and moved from the inbox to bad files directory
        /// //      * FileAbortException: file will be aborted and left in the inbox directory
        /// //      * Any generic Exception: file will be aborted and left in the inbox directory
        ///     
        /// // If an exception is raised, the transaction will be aborted
        /// 
        /// // If this method returns gracefully, the file will be committed and moved to the archive directory (or deleted based on the creation options), and the transaction will be committed
        /// </code>
        /// </summary>
        /// <param name="lpFileInfo"><see cref="LPFileInfo"/> that contains file information including file name and the content in the desired format</param>
        abstract protected void ProcessFile(LPFileInfo lpFileInfo);

        /// <summary>
        /// A method that will be called periodically as per the configuration
        /// </summary>
        /// <returns>Return true to keep the method firing, false to disable periodic check.</returns>
        abstract protected bool PeriodicCheck();

        abstract protected void OnBadFileException(BadFileException bfEx);
        abstract protected void OnFileAbortException(FileAbortException faEx);
        abstract protected void OnGenericException(Exception ex, string fileName);

        /// <summary>
        /// Should be called when starting the service to initialize
        /// </summary>
        public void Start()
        {
            _runningTasks = new List<Task>();

            ShutdownCompletedEvent = new ManualResetEventSlim(false);

            _isShuttingdown = false;

            // Create Timer that never fires
            _periodicTimer = new Timer(this.InternalPeriodicCheck, null, Timeout.Infinite, Timeout.Infinite);

            _mainThread = new Thread(MainThreadMethod);
            _mainThread.IsBackground = true;
            _mainThread.Start();


           // LPLogger.Information("FileSystemWatcherService worker thread started successfully.");
        }

        /// <summary>
        /// Should be called when stopping the service to deinitialize
        /// </summary>
        /// <param name="gracePeriodInMilliseconds"></param>
        public void Stop(int gracePeriodInMilliseconds)
        {
            _shutdownGracePeriodInMilliseconds = gracePeriodInMilliseconds;
            _isShuttingdown = true;
        }

        /// <summary>
        /// Should be called to terminate the service promptly, should be used if the application is not shut down properly by waiting on the ShutdownCompletedEvent
        /// </summary>
        public void Abort()
        {
            if ((_mainThread != null) && (_mainThread.IsAlive))
            {
                _mainThread.Abort();
            }

            if (_mainThread != null)
            {
                LPLogger.Information("FileSystemWatcherService Worker thread state after aborting: " + _mainThread.ThreadState.ToString());
            }
        }

        private void InternalPeriodicCheck(object state)
        {
            if (_isShuttingdown)
            {
                return;
            }

            bool reschedule = true;
            try
            {
                reschedule = PeriodicCheck();
            }
            catch (Exception ex)
            {
                LPLogger.Error("FileSystemWatcherService.InternalPeriodicCheck: Severe error occured while calling the PeriodicCheck method; refer to next entry for more details.");
                LPLogger.Error(ex);
            }
            finally
            {
                if (reschedule && !_isShuttingdown)
                {
                    _periodicTimer.Change(_periodicCheckPeriodInMilliseconds, Timeout.Infinite);
                }
            }
        }

        private void MainThreadMethod()
        {
            try
            {
                InternalInitialize();
            }
            catch (Exception ex)
            {
                LPLogger.Error("FileSystemWatcherService had errors while initializing and stopped working, consult the next error for details. Please restart the service after fixing the problem.");
                LPLogger.Error(ex);
                return;
            }

            while (!_isShuttingdown)
            {
                LPFileInfo lpFileInfo = null;
                bool isIdle = true;

                try
                {
                    if (_maxConcurrentTasks == 1) // For the special case of _maxConcurrentRequests = 1, we trun to work in a fully "Synchronous" way
                    {
                        if (_fileWatcher.GetNextFile(out lpFileInfo, _fileReadMode))
                        {
                            InternalProcessFile(lpFileInfo);
                            isIdle = false;
                        }
                    }
                    else // Process all existing file Asynchronously - in batches of _maxConcurrentRequests
                    {
                        while (!_isShuttingdown && _fileWatcher.GetNextFile(out lpFileInfo, _fileReadMode))
                        {
                            lock (_runningTasksLock)
                            {
                                if (_runningTasks.Count < _maxConcurrentTasks)
                                {
                                    Task task = new Task(InternalProcessFile, lpFileInfo);
                                    _runningTasks.Add(task);

                                    Task cwt = task.ContinueWith(t =>
                                        {
                                            lock (_runningTasksLock)
                                            {
                                                _runningTasks.Remove(t);
                                            }
                                        }, TaskContinuationOptions.ExecuteSynchronously);

                                    task.Start();
                                }
                                else
                                {
                                    _fileWatcher.AbortFile(lpFileInfo.FileName);
                                    break;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LPLogger.Error("FileSystemWatcherService.MainThreadMethod: Severe error occured while processing file " + lpFileInfo != null ? lpFileInfo.FileName : "{Not known yet!}");
                    LPLogger.Error(ex);
                }

                // Done processing files; wait a bit if we are idle then check again...
                if (!_isShuttingdown && isIdle) Thread.Sleep(_idleTimeWaitPeriodInMilliseconds);
            }

            // If we are here, that means we were asked to shut down
            try
            {
                InternalDeinitialize();
            }
            catch (Exception ex)
            {
                LPLogger.Error("FileSystemWatcherService had errors while deinitializing, consult the next error for details. Please restart the service after fixing the problem.");
                LPLogger.Error(ex);
            }
        }
 
        private void InternalInitialize()
        {
            ConfigService serviceConfig = FileSystemWatcherServiceConfigManager.Services[ServiceConfigurationName];
           
            switch (serviceConfig.FileWatcherType)
            {
                case LPFileWatcherType.FTP:
                    _fileWatcher = new SFTPFileWatcher(serviceConfig);
                    break;
                case LPFileWatcherType.Windows:
                    _fileWatcher = new LPFileSystemWatcher(serviceConfig);
                    break;
                case LPFileWatcherType.SFTP:
                    _fileWatcher = new SFTPFileWatcher(serviceConfig);
                    break;
                default:
                    _fileWatcher = new LPFileSystemWatcher(serviceConfig);
                    break;
            }

            _idleTimeWaitPeriodInMilliseconds = serviceConfig.IdleTimeWaitPeriodInMilliseconds;
            _fileReadMode = serviceConfig.FileReadMode;

            if (serviceConfig.MaxConcurrentRequests < 1)
            {
                _maxConcurrentTasks = 1;
                LPLogger.Warning(string.Format("Max Concurrent Requests cannot be less than 1. value provided was '{0}'. The maximum is set automatically to 1.", serviceConfig.MaxConcurrentRequests));
            }
            else
            {
                _maxConcurrentTasks = serviceConfig.MaxConcurrentRequests;
            }

            Initialize();

            // Initialize the timer to run for the first time if it is enabled
            if (serviceConfig.EnablePeriodicCheck)
            {
                _periodicCheckPeriodInMilliseconds = serviceConfig.PeriodicCheckPeriodInMilliseconds;

                if (serviceConfig.RunPeriodicCheckImmediately)
                {
                    _periodicTimer.Change(0, Timeout.Infinite);
                }
                else
                {
                    _periodicTimer.Change(_periodicCheckPeriodInMilliseconds, Timeout.Infinite);
                }
            }
        }

        private void InternalDeinitialize()
        {
            Deinitialize();

            if (_runningTasks.Count == 0 || Task.WaitAll(_runningTasks.ToArray(), _shutdownGracePeriodInMilliseconds))
            {
                LPLogger.Information("FileSystemWatcherService stopped successfully.");
            }
            else
            {
                LPLogger.Information("FileSystemWatcherService couldn't stop in a timely manner.");
            }

            ShutdownCompletedEvent.Set();
        }

        private void InternalProcessFile(object state)
        {
            LPFileInfo lpFileInfo = null;
            try
            {
                if (_isShuttingdown)
                {
                    return;
                }

                lpFileInfo = (LPFileInfo)state;

                using (TransactionScope scope = new TransactionScope())
                {
                    ProcessFile(lpFileInfo);

                    _fileWatcher.CommitFile(lpFileInfo.FileName);

                    scope.Complete();

                }
            }
            catch (BadFileException bfEx)
            {
                LPLogger.Error(string.Format("FileSystemWatcherService.InternalProcessFile: Bad File. File name:'{0}', Reason:'{1}'", bfEx.FileName, bfEx.Reason));

                try { OnBadFileException(bfEx); }
                catch { }

                _fileWatcher.MarkAsBadFile(bfEx.FileName);
            }
            catch (FileAbortException faEx)
            {
                LPLogger.Error(string.Format("FileSystemWatcherService.InternalProcessFile: File Aborted. File name:'{0}', Reason:'{1}'", faEx.FileName, faEx.Reason));

                try { OnFileAbortException(faEx); }
                catch { }

                _fileWatcher.AbortFile(faEx.FileName);
            }
            catch (Exception ex)
            {
                LPLogger.Error("FileSystemWatcherService.InternalProcessFile: Severe error occured while processing file " + lpFileInfo != null ? lpFileInfo.FileName : "{Not known yet!}");
                LPLogger.Error(ex);

                try { OnGenericException(ex, lpFileInfo.FileName); }
                catch { }

                _fileWatcher.AbortFile(lpFileInfo.FileName);
            }
            finally
            {
                if (lpFileInfo != null && (lpFileInfo.FileReadMode & LPFileReadMode.ReadFileStream) != 0)
                {
                    if (lpFileInfo.FileStream != null)
                    {
                        lpFileInfo.FileStream.Dispose();
                    }
                }
            }
        }
    }
}
