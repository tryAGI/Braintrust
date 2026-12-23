#nullable enable

namespace Braintrust
{
    public partial interface IIngestKeysClient
    {
        /// <summary>
        /// Update ingest key<br/>
        /// Change the name or replace the policy without rotating the key. Omit the policy to preserve it or send null to clear it. Requires project create_acls and delete_acls permissions. Changes can take up to 70 seconds to take effect.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.UpdateIngestKeyResponse> UpdateIngestKeyAsync(
            global::System.Guid id,

            global::Braintrust.UpdateIngestKeyRequest request,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update ingest key<br/>
        /// Change the name or replace the policy without rotating the key. Omit the policy to preserve it or send null to clear it. Requires project create_acls and delete_acls permissions. Changes can take up to 70 seconds to take effect.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.UpdateIngestKeyResponse>> UpdateIngestKeyAsResponseAsync(
            global::System.Guid id,

            global::Braintrust.UpdateIngestKeyRequest request,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update ingest key<br/>
        /// Change the name or replace the policy without rotating the key. Omit the policy to preserve it or send null to clear it. Requires project create_acls and delete_acls permissions. Changes can take up to 70 seconds to take effect.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="policy"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.UpdateIngestKeyResponse> UpdateIngestKeyAsync(
            global::System.Guid id,
            string? name = default,
            global::Braintrust.UpdateIngestKeyRequestPolicy? policy = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}