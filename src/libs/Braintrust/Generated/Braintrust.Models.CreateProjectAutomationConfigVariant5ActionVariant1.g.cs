
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateProjectAutomationConfigVariant5ActionVariant1
    {
        /// <summary>
        /// The type of action to take
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.CreateProjectAutomationConfigVariant5ActionVariant1TypeJsonConverter))]
        public global::Braintrust.CreateProjectAutomationConfigVariant5ActionVariant1Type Type { get; set; }

        /// <summary>
        /// The webhook URL to send the request to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Custom HTTP headers to send with the webhook request
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        public global::System.Collections.Generic.IList<global::Braintrust.AnyOf<global::Braintrust.CreateProjectAutomationConfigVariant5ActionVariant1HeaderVariant1, global::Braintrust.CreateProjectAutomationConfigVariant5ActionVariant1HeaderVariant2>>? Headers { get; set; }

        /// <summary>
        /// Formatting instructions for Loop to use when generating notifications for [custom scheduled tasks](https://docs.braintrust.dev/loop/automations#create-a-loop-automation). These instructions do not affect the notification format for log alerts, Pattern alerts, environment alerts, Digest reports, or time window alerts that do not use Loop.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("formatting_prompt")]
        public string? FormattingPrompt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProjectAutomationConfigVariant5ActionVariant1" /> class.
        /// </summary>
        /// <param name="url">
        /// The webhook URL to send the request to
        /// </param>
        /// <param name="type">
        /// The type of action to take
        /// </param>
        /// <param name="headers">
        /// Custom HTTP headers to send with the webhook request
        /// </param>
        /// <param name="formattingPrompt">
        /// Formatting instructions for Loop to use when generating notifications for [custom scheduled tasks](https://docs.braintrust.dev/loop/automations#create-a-loop-automation). These instructions do not affect the notification format for log alerts, Pattern alerts, environment alerts, Digest reports, or time window alerts that do not use Loop.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateProjectAutomationConfigVariant5ActionVariant1(
            string url,
            global::Braintrust.CreateProjectAutomationConfigVariant5ActionVariant1Type type,
            global::System.Collections.Generic.IList<global::Braintrust.AnyOf<global::Braintrust.CreateProjectAutomationConfigVariant5ActionVariant1HeaderVariant1, global::Braintrust.CreateProjectAutomationConfigVariant5ActionVariant1HeaderVariant2>>? headers,
            string? formattingPrompt)
        {
            this.Type = type;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Headers = headers;
            this.FormattingPrompt = formattingPrompt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProjectAutomationConfigVariant5ActionVariant1" /> class.
        /// </summary>
        public CreateProjectAutomationConfigVariant5ActionVariant1()
        {
        }

    }
}