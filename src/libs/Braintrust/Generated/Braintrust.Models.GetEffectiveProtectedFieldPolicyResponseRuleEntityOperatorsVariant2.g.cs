
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2TypeJsonConverter))]
        public global::Braintrust.GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("salt")]
        public string? Salt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="salt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2(
            global::Braintrust.GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2Type type,
            string? salt)
        {
            this.Type = type;
            this.Salt = salt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2" /> class.
        /// </summary>
        public GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2()
        {
        }

    }
}