
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Braintrust-controlled metadata about the experiment.
    /// </summary>
    public sealed partial class CreateExperimentInternalMetadata
    {
        /// <summary>
        /// BTQL filter payload used to evaluate a subset of a linked dataset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_filter")]
        public object? DatasetFilter { get; set; }

        /// <summary>
        /// Parameter values submitted by the UI for this remote-eval experiment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remote_eval_parameters")]
        public object? RemoteEvalParameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remote_eval_parameters_project_id")]
        public global::System.Guid? RemoteEvalParametersProjectId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateExperimentInternalMetadata" /> class.
        /// </summary>
        /// <param name="datasetFilter">
        /// BTQL filter payload used to evaluate a subset of a linked dataset.
        /// </param>
        /// <param name="remoteEvalParameters">
        /// Parameter values submitted by the UI for this remote-eval experiment.
        /// </param>
        /// <param name="remoteEvalParametersProjectId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateExperimentInternalMetadata(
            object? datasetFilter,
            object? remoteEvalParameters,
            global::System.Guid? remoteEvalParametersProjectId)
        {
            this.DatasetFilter = datasetFilter;
            this.RemoteEvalParameters = remoteEvalParameters;
            this.RemoteEvalParametersProjectId = remoteEvalParametersProjectId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateExperimentInternalMetadata" /> class.
        /// </summary>
        public CreateExperimentInternalMetadata()
        {
        }

    }
}