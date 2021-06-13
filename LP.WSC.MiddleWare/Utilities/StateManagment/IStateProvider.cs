namespace LP.Core.Utilities.StateManagment
{
    /// <summary>
    /// This interface to decide the type of application
    /// </summary>
    public interface IStateProvider
    {
        object this[string key] { get; set; }
        object Get(string key);

        void Set(string key, object value);

        void Remove(string key);

        void Clear();
    }
}