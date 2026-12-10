
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchProjectSettingsPatternAlertDestinationVariant3
    {
        /// <summary>
        /// The type of action to take
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PatchProjectSettingsPatternAlertDestinationVariant3TypeJsonConverter))]
        public global::Braintrust.PatchProjectSettingsPatternAlertDestinationVariant3Type Type { get; set; }

        /// <summary>
        /// The data-plane secret containing the PagerDuty routing key
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("routing_key_secret_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid RoutingKeySecretName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("severity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PatchProjectSettingsPatternAlertDestinationVariant3SeverityJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.PatchProjectSettingsPatternAlertDestinationVariant3Severity Severity { get; set; }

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
        /// Initializes a new instance of the <see cref="PatchProjectSettingsPatternAlertDestinationVariant3" /> class.
        /// </summary>
        /// <param name="routingKeySecretName">
        /// The data-plane secret containing the PagerDuty routing key
        /// </param>
        /// <param name="severity"></param>
        /// <param name="type">
        /// The type of action to take
        /// </param>
        /// <param name="formattingPrompt">
        /// Formatting instructions for Loop to use when generating notifications for [custom scheduled tasks](https://docs.braintrust.dev/loop/automations#create-a-loop-automation). These instructions do not affect the notification format for log alerts, Pattern alerts, environment alerts, Digest reports, or time window alerts that do not use Loop.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchProjectSettingsPatternAlertDestinationVariant3(
            global::System.Guid routingKeySecretName,
            global::Braintrust.PatchProjectSettingsPatternAlertDestinationVariant3Severity severity,
            global::Braintrust.PatchProjectSettingsPatternAlertDestinationVariant3Type type,
            string? formattingPrompt)
        {
            this.Type = type;
            this.RoutingKeySecretName = routingKeySecretName;
            this.Severity = severity;
            this.FormattingPrompt = formattingPrompt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchProjectSettingsPatternAlertDestinationVariant3" /> class.
        /// </summary>
        public PatchProjectSettingsPatternAlertDestinationVariant3()
        {
        }

    }
}