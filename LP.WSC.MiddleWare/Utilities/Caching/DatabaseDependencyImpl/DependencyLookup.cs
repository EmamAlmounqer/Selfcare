using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Threading;

namespace LP.Core.Utilities.Caching.DatabaseDependencyImpl
{
    /// <summary> 
    /// Denotes an item dependency lookup table 
    /// </summary> 
    internal class DependencyLookup
    {
        private Hashtable _dependencyLookup = new Hashtable();
        private DateTime _lastSynchTime = DateTime.Now;
        private ReaderWriterLockSlim _rwLock = new ReaderWriterLockSlim();

        /// <summary> 
        /// Gets the latest synchronization time done with the dependency lookup 
        /// </summary> 
        public DateTime LastSynchTime
        {
            get { return _lastSynchTime; }
        }

        /// <summary> 
        /// Gets the count of the internal hashtable 
        /// </summary> 
        public int Count
        {
            get
            {
                _rwLock.EnterReadLock();
                try
                {
                    return _dependencyLookup.Count;
                }
                finally
                {
                    _rwLock.ExitReadLock();
                }
            }
        }

        /// <summary> 
        /// Creates a new instance of <see cref="DependencyLookup" />. 
        /// </summary> 
        public DependencyLookup()
        {
        }

        /// <summary> 
        /// Adds a new entry to the internal lookup 
        /// </summary> 
        /// <param name="entry">the new entry key</param> 
        public void Add(string entry)
        {
            _rwLock.EnterWriteLock();
            try
            {
                _dependencyLookup[entry] = false;
            }
            finally
            {
                _rwLock.ExitWriteLock();
            }
        }

        /// <summary> 
        /// Checks whether an entry is expired or not 
        /// </summary> 
        /// <param name="entry">the entry key</param> 
        /// <returns>true if the entry has expired, false otherwise</returns> 
        public bool HasExpired(string entry)
        {
            _rwLock.EnterReadLock();
            try
            {
                if (_dependencyLookup.ContainsKey(entry))
                {
                    bool isExpired = (bool)_dependencyLookup[entry];
                    return isExpired;
                }
                else
                {
                    return true;
                }
            }
            finally
            {
                _rwLock.ExitReadLock();

            }
        }

        /// <summary> 
        /// Marks a list of entries as "Expired" and updates the last synchronization time 
        /// </summary> 
        /// <param name="updatedDependencies">list of entries to expire</param> 
        /// <param name="lastSynchTime">last synchronization time</param> 
        public void MarkAsExpired(ref string[] updatedDependencies, DateTime lastSynchTime)
        {
            _lastSynchTime = lastSynchTime;

            if (updatedDependencies == null | updatedDependencies.Length <= 0) return;

            _rwLock.EnterWriteLock();
            try
            {
                foreach (string entry in updatedDependencies)
                {
                    if (_dependencyLookup.ContainsKey(entry))
                    {
                        _dependencyLookup[entry] = true;
                    }
                }
            }
            finally
            {
                _rwLock.ExitWriteLock();
            }
        }
    } 
}
