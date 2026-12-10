
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FunctionDataConversationConfigVariant1AgentVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.FunctionDataConversationConfigVariant1AgentVariant2TypeJsonConverter))]
        public global::Braintrust.FunctionDataConversationConfigVariant1AgentVariant2Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authentication")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.FunctionDataConversationConfigVariant1AgentVariant2AuthenticationJsonConverter))]
        public global::Braintrust.FunctionDataConversationConfigVariant1AgentVariant2Authentication? Authentication { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credentials_secret")]
        public string? CredentialsSecret { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("server_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServerUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionDataConversationConfigVariant1AgentVariant2" /> class.
        /// </summary>
        /// <param name="serverUrl"></param>
        /// <param name="type"></param>
        /// <param name="authentication"></param>
        /// <param name="credentialsSecret"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FunctionDataConversationConfigVariant1AgentVariant2(
            string serverUrl,
            global::Braintrust.FunctionDataConversationConfigVariant1AgentVariant2Type type,
            global::Braintrust.FunctionDataConversationConfigVariant1AgentVariant2Authentication? authentication,
            string? credentialsSecret)
        {
            this.Type = type;
            this.Authentication = authentication;
            this.CredentialsSecret = credentialsSecret;
            this.ServerUrl = serverUrl ?? throw new global::System.ArgumentNullException(nameof(serverUrl));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionDataConversationConfigVariant1AgentVariant2" /> class.
        /// </summary>
        public FunctionDataConversationConfigVariant1AgentVariant2()
        {
        }

    }
}