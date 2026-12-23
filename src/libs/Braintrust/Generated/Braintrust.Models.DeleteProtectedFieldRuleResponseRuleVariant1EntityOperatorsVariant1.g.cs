
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1TypeJsonConverter))]
        public global::Braintrust.DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1(
            global::Braintrust.DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1" /> class.
        /// </summary>
        public DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1()
        {
        }

    }
}