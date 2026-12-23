#nullable enable

namespace Braintrust
{
    public partial interface IIngestKeysClient
    {
        /// <summary>
        /// Delete ingest key<br/>
        /// Permanently delete an ingest key. This action cannot be undone. Cached authorization can keep the key working for up to 70 seconds. Requires project delete_acls permission.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.DeleteIngestKeyResponse> DeleteIngestKeyAsync(
            global::System.Guid id,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete ingest key<br/>
        /// Permanently delete an ingest key. This action cannot be undone. Cached authorization can keep the key working for up to 70 seconds. Requires project delete_acls permission.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.DeleteIngestKeyResponse>> DeleteIngestKeyAsResponseAsync(
            global::System.Guid id,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}