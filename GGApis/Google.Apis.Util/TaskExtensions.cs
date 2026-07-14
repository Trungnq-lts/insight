using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Util
{
    internal static class TaskExtensions
    {
        /// <summary>
        /// Returns a task which can be cancelled by the given cancellation token, but otherwise observes the original
        /// task's state. This does *not* cancel any work that the original task was doing, and should be used carefully.
        /// </summary>
        internal static Task<T> WithCancellationToken<T>(this Task<T> task, CancellationToken cancellationToken)
        {
            if (!cancellationToken.CanBeCanceled)
            {
                return task;
            }
            return ImplAsync();
            async Task<T> ImplAsync()
            {
                TaskCompletionSource<T> cts = new TaskCompletionSource<T>();
                using (cancellationToken.Register(delegate
                {
                    cts.TrySetCanceled();
                }))
                {
                    return await (await Task.WhenAny<T>(task, cts.Task).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
                }
            }
        }
    }
}
