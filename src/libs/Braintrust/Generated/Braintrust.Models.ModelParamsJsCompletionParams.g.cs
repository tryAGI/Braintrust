
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelParamsJsCompletionParams
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_cache")]
        public bool? UseCache { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.ModelParamsJsCompletionParamsReasoningModeJsonConverter))]
        public global::Braintrust.ModelParamsJsCompletionParamsReasoningMode? ReasoningMode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning_enabled")]
        public bool? ReasoningEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning_budget")]
        public double? ReasoningBudget { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelParamsJsCompletionParams" /> class.
        /// </summary>
        /// <param name="useCache"></param>
        /// <param name="reasoningMode"></param>
        /// <param name="reasoningEnabled"></param>
        /// <param name="reasoningBudget"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelParamsJsCompletionParams(
            bool? useCache,
            global::Braintrust.ModelParamsJsCompletionParamsReasoningMode? reasoningMode,
            bool? reasoningEnabled,
            double? reasoningBudget)
        {
            this.UseCache = useCache;
            this.ReasoningMode = reasoningMode;
            this.ReasoningEnabled = reasoningEnabled;
            this.ReasoningBudget = reasoningBudget;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelParamsJsCompletionParams" /> class.
        /// </summary>
        public ModelParamsJsCompletionParams()
        {
        }

    }
}