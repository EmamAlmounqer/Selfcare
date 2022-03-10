using System.Collections.Generic;

namespace LP.Core.Utilities.StateManagment
{
    internal class WinStateProvider : IStateProvider
    {
        private Dictionary<string, object> _container = new Dictionary<string, object>();

        #region IStateProvider Members

        public object this[string key]
        {
            get { return _container[key]; }
            set { _container[key] = value; }
        }

        /// <summary>
        /// Gets the information form the state
        /// </summary>
        /// <param name="key">The index of the wanted value</param>
        /// <returns></returns>
        public object Get(string key)
        {
            return _container[key];
        }

        /// <summary>
        /// Sets the information in the session
        /// </summary>
        /// <param name="key">The index of the value</param>
        /// <param name="value">The value that wanted to be saved in the session</param>
        public void Set(string key, object value)
        {
            _container[key] = value;
        }

        /// <summary>
        /// Remove a value from the state
        /// </summary>
        /// <param name="key">the index of the wanted value</param>
        public void Remove(string key)
        {
            _container.Remove(key);
        }

        /// <summary>
        /// Remove all the values from the state
        /// </summary>
        public void Clear()
        {
            _container.Clear();
        }

        #endregion
    }
}