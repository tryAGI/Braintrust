#nullable enable

namespace Braintrust
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Partially update project<br/>
        /// Partially update a project object. Specify the fields to update in the payload. Any object-type fields will be deep-merged with existing content. Currently we do not support removing fields or setting them to null.
        /// </summary>
        /// <param name="projectId">
        /// Project id
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.Project> PatchProjectIdAsync(
            global::System.Guid projectId,

            global::Braintrust.PatchProject request,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Partially update project<br/>
        /// Partially update a project object. Specify the fields to update in the payload. Any object-type fields will be deep-merged with existing content. Currently we do not support removing fields or setting them to null.
        /// </summary>
        /// <param name="projectId">
        /// Project id
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.Project>> PatchProjectIdAsResponseAsync(
            global::System.Guid projectId,

            global::Braintrust.PatchProject request,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Partially update project<br/>
        /// Partially update a project object. Specify the fields to update in the payload. Any object-type fields will be deep-merged with existing content. Currently we do not support removing fields or setting them to null.
        /// </summary>
        /// <param name="projectId">
        /// Project id
        /// </param>
        /// <param name="name">
        /// Name of the project
        /// </param>
        /// <param name="description"></param>
        /// <param name="userId"></param>
        /// <param name="settings">
        /// Project settings. Patch operations replace all settings, so make sure you include all settings you want to keep.
        /// </param>
        /// <param name="patternAutoInvestigateMinSeverity">
        /// Lowest severity that starts an investigation when a Pattern opens or reopens. Send this field on its own. Set it to null to disable automatic investigations.
        /// </param>
        /// <param name="onlyIfUnset">
        /// When provided, patch only settings.user_id_fields or settings.session_id_fields and preserve other settings. True initializes an unset field; false explicitly overrides or clears it. Initialization requires one field path.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.Project> PatchProjectIdAsync(
            global::System.Guid projectId,
            string? name = default,
            string? description = default,
            string? userId = default,
            global::Braintrust.PatchProjectSettings? settings = default,
            global::Braintrust.PatchProjectPatternAutoInvestigateMinSeverity? patternAutoInvestigateMinSeverity = default,
            bool? onlyIfUnset = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}