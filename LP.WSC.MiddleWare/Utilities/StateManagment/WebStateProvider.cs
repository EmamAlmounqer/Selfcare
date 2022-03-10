using System;
using System.Web;

namespace LP.Core.Utilities.StateManagment
{
    /// <summary>
    /// A class to mainain the web application session managment
    /// </summary>
    internal class WebStateProvider : IStateProvider
    {
        public WebStateProvider()
        {
            if (HttpContext.Current == null)
            {
                throw new Exception("Can not initialize Web State Provider on a non-Web environment");
            }
        }

        #region IStateProvider Members

        public object this[string key]
        {
            get { return HttpContext.Current.Session[key]; }
            set { HttpContext.Current.Session[key] = value; }
        }

        /// <summary>
        /// Gets the information form the state
        /// </summary>
        /// <param name="key">The index of the wanted value</param>
        /// <returns></returns>
        public object Get(string key)
        {
            return HttpContext.Current.Session[key];
        }

        /// <summary>
        /// Sets the information in the session
        /// </summary>
        /// <param name="key">The index of the value</param>
        /// <param name="value">The value that wanted to be saved in the session</param>
        public void Set(string key, object value)
        {
            HttpContext.Current.Session[key] = value;
        }

        /// <summary>
        /// Remove a value from the state
        /// </summary>
        /// <param name="key">the index of the wanted value</param>
        public void Remove(string key)
        {
            HttpContext.Current.Session.Remove(key);
        }

        /// <summary>
        /// Remove all the values from the state
        /// </summary>
        public void Clear()
        {
            HttpContext.Current.Session.Clear();
        }

        #endregion
    }
}