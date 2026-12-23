#nullable enable

namespace Braintrust
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// List models<br/>
        /// List models in the model catalog, sorted by ID. To paginate, use either `starting_after` or `ending_before`.
        /// </summary>
        /// <param name="limit">
        /// Limit the number of objects to return<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="startingAfter"></param>
        /// <param name="endingBefore"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.ModelList> ListModelsAsync(
            int? limit = default,
            string? startingAfter = default,
            string? endingBefore = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List models<br/>
        /// List models in the model catalog, sorted by ID. To paginate, use either `starting_after` or `ending_before`.
        /// </summary>
        /// <param name="limit">
        /// Limit the number of objects to return<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="startingAfter"></param>
        /// <param name="endingBefore"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.ModelList>> ListModelsAsResponseAsync(
            int? limit = default,
            string? startingAfter = default,
            string? endingBefore = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}