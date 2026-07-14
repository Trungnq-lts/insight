using System.Threading.Tasks;

namespace Google.Apis.Util.Store
{
    /// <summary>
    /// A null datastore. Nothing is stored, nothing is retrievable.
    /// </summary>
    public class NullDataStore : IDataStore
    {
        private static readonly Task s_completedTask = CompletedTask<int>();

        private static Task<T> CompletedTask<T>()
        {
            TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
            taskCompletionSource.SetResult(default(T));
            return taskCompletionSource.Task;
        }

        /// <inheritdoc />
        public Task ClearAsync()
        {
            return s_completedTask;
        }

        /// <inheritdoc />
        public Task DeleteAsync<T>(string key)
        {
            return s_completedTask;
        }

        /// <summary>
        /// Asynchronously returns the stored value for the given key or <c>null</c> if not found.
        /// This implementation of <see cref="T:Google.Apis.Util.Store.IDataStore" /> will always return a completed task
        /// with a result of <c>null</c>. 
        /// </summary>
        /// <typeparam name="T">The type to retrieve from the data store.</typeparam>
        /// <param name="key">The key to retrieve its value.</param>
        /// <returns>Always <c>null</c>.</returns>
        public Task<T> GetAsync<T>(string key)
        {
            return CompletedTask<T>();
        }

        /// <summary>
        /// Asynchronously stores the given value for the given key (replacing any existing value).
        /// This implementation of <see cref="T:Google.Apis.Util.Store.IDataStore" /> does not store the value,
        /// and will not return it in future calls to <see cref="M:Google.Apis.Util.Store.NullDataStore.GetAsync``1(System.String)" />. 
        /// </summary>
        /// <typeparam name="T">The type to store in the data store.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns>A task that completes immediately.</returns>
        public Task StoreAsync<T>(string key, T value)
        {
            return s_completedTask;
        }
    }
}
