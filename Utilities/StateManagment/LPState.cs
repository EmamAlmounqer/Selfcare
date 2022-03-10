using System.Configuration;

namespace LP.Core.Utilities.StateManagment
{
    /// <summary>
    /// Class to maintain the session state managment 
    /// </summary>
    public abstract class LPState
    {
        private static IStateProvider _session = null;

        /// <summary>
        /// Constructoer do decide if the application is Web or Windows application
        /// </summary>
        static LPState()
        {
            string providerType = "Web";

            try
            {
                //Get the value from the app.config
                providerType =
                    ConfigurationManager.AppSettings[
                        "LP.Core.Utilities.StateManagment.LPState.ProviderType"];
            }
            catch
            {
            }

            if (providerType == "Win")
            {
                _session = new WinStateProvider();
            }
            else
            {
                _session = new WebStateProvider();
            }
        }

        public static IStateProvider Session
        {
            get { return _session; }
        }
    }
}