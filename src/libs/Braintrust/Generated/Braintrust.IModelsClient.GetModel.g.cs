#nullable enable

namespace Braintrust
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// Get model<br/>
        /// Get a model's schemas, UI mappings, and capabilities.
        /// </summary>
        /// <param name="provider">
        /// Model provider
        /// </param>
        /// <param name="model">
        /// Model name
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.Model> GetModelAsync(
            string provider,
            string model,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get model<br/>
        /// Get a model's schemas, UI mappings, and capabilities.
        /// </summary>
        /// <param name="provider">
        /// Model provider
        /// </param>
        /// <param name="model">
        /// Model name
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.Model>> GetModelAsResponseAsync(
            string provider,
            string model,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}