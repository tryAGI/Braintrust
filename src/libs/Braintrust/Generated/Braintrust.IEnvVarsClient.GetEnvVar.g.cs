#nullable enable

namespace Braintrust
{
    public partial interface IEnvVarsClient
    {
        /// <summary>
        /// List env vars<br/>
        /// List out all env vars. The env vars are sorted by creation date, with the most recently-created env vars coming first
        /// </summary>
        /// <param name="limit">
        /// Limit the number of objects to return
        /// </param>
        /// <param name="ids">
        /// Filter search results to a particular set of object IDs. To specify a list of IDs, include the query param multiple times
        /// </param>
        /// <param name="envVarName">
        /// Name of the env_var to search for
        /// </param>
        /// <param name="objectType">
        /// The type of the object the environment variable is scoped for
        /// </param>
        /// <param name="objectId">
        /// The id of the object the environment variable is scoped for
        /// </param>
        /// <param name="secretCategory">
        /// The category of the secret: env_var for regular environment variables, ai_provider for AI provider API keys, sandbox_provider for sandbox provider credentials, automation_integration for automation delivery credentials
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.GetEnvVarResponse> GetEnvVarAsync(
            global::Braintrust.EnvVarObjectType objectType,
            global::System.Guid objectId,
            int? limit = default,
            global::Braintrust.Ids? ids = default,
            string? envVarName = default,
            global::Braintrust.EnvVarSecretCategory? secretCategory = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List env vars<br/>
        /// List out all env vars. The env vars are sorted by creation date, with the most recently-created env vars coming first
        /// </summary>
        /// <param name="limit">
        /// Limit the number of objects to return
        /// </param>
        /// <param name="ids">
        /// Filter search results to a particular set of object IDs. To specify a list of IDs, include the query param multiple times
        /// </param>
        /// <param name="envVarName">
        /// Name of the env_var to search for
        /// </param>
        /// <param name="objectType">
        /// The type of the object the environment variable is scoped for
        /// </param>
        /// <param name="objectId">
        /// The id of the object the environment variable is scoped for
        /// </param>
        /// <param name="secretCategory">
        /// The category of the secret: env_var for regular environment variables, ai_provider for AI provider API keys, sandbox_provider for sandbox provider credentials, automation_integration for automation delivery credentials
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.GetEnvVarResponse>> GetEnvVarAsResponseAsync(
            global::Braintrust.EnvVarObjectType objectType,
            global::System.Guid objectId,
            int? limit = default,
            global::Braintrust.Ids? ids = default,
            string? envVarName = default,
            global::Braintrust.EnvVarSecretCategory? secretCategory = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}