using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LP.Core.Utilities.Caching.DatabaseDependencyImpl.DataAccess
{
    public interface IDataAccess
    {
        /// <summary> 
        /// Returns the updated dependencies since the last synchronization time 
        /// </summary> 
        /// <param name="lastSynchTime">last time a synchronization occured</param> 
        /// <returns>string array of updated dependency keys</returns> 
        /// <remarks>The function as well updates the lastSynchTime parameter</remarks> 
        string[] GetUpdatedDependencies(ref DateTime lastSynchTime);
    } 
}
