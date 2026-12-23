
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Optional per-entity ingest redaction operators (keys are entity types or 'DEFAULT'), mapping to { type: 'replace' } or { type: 'hash', salt?: '&lt;16-256 chars&gt;' }. Only valid on ingest redact rules.
    /// </summary>
    public sealed partial class GetEffectiveProtectedFieldPolicyResponseRuleEntityOperators
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}