
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Format { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_schema")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object InputSchema { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_schema")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object OutputSchema { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("standardized_output_schema")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object StandardizedOutputSchema { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ui")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.ModelVariant2Ui Ui { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capabilities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Capabilities { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelVariant2" /> class.
        /// </summary>
        /// <param name="format"></param>
        /// <param name="inputSchema"></param>
        /// <param name="outputSchema"></param>
        /// <param name="standardizedOutputSchema"></param>
        /// <param name="ui"></param>
        /// <param name="capabilities"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelVariant2(
            string format,
            object inputSchema,
            object outputSchema,
            object standardizedOutputSchema,
            global::Braintrust.ModelVariant2Ui ui,
            global::System.Collections.Generic.IList<string> capabilities)
        {
            this.Format = format ?? throw new global::System.ArgumentNullException(nameof(format));
            this.InputSchema = inputSchema ?? throw new global::System.ArgumentNullException(nameof(inputSchema));
            this.OutputSchema = outputSchema ?? throw new global::System.ArgumentNullException(nameof(outputSchema));
            this.StandardizedOutputSchema = standardizedOutputSchema ?? throw new global::System.ArgumentNullException(nameof(standardizedOutputSchema));
            this.Ui = ui ?? throw new global::System.ArgumentNullException(nameof(ui));
            this.Capabilities = capabilities ?? throw new global::System.ArgumentNullException(nameof(capabilities));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelVariant2" /> class.
        /// </summary>
        public ModelVariant2()
        {
        }

    }
}