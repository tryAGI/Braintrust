
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Provider-native request for a model from the model catalog
    /// </summary>
    public sealed partial class PromptBlockDataModelRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PromptBlockDataModelRequestTypeJsonConverter))]
        public global::Braintrust.PromptBlockDataModelRequestType Type { get; set; }

        /// <summary>
        /// Model ID from the model catalog in `{provider}/{model}` format, for example `braintrust/jev-latest`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Provider-native request body for the specified model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Request { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptBlockDataModelRequest" /> class.
        /// </summary>
        /// <param name="model">
        /// Model ID from the model catalog in `{provider}/{model}` format, for example `braintrust/jev-latest`
        /// </param>
        /// <param name="request">
        /// Provider-native request body for the specified model
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PromptBlockDataModelRequest(
            string model,
            object request,
            global::Braintrust.PromptBlockDataModelRequestType type)
        {
            this.Type = type;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Request = request ?? throw new global::System.ArgumentNullException(nameof(request));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptBlockDataModelRequest" /> class.
        /// </summary>
        public PromptBlockDataModelRequest()
        {
        }

    }
}