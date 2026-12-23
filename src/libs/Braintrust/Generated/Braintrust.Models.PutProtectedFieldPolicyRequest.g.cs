
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutProtectedFieldPolicyRequest
    {
        /// <summary>
        /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope_object_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PutProtectedFieldPolicyRequestScopeObjectTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.PutProtectedFieldPolicyRequestScopeObjectType ScopeObjectType { get; set; }

        /// <summary>
        /// UUID of the organization or project that owns the policy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope_object_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ScopeObjectId { get; set; }

        /// <summary>
        /// Object type the policy applies to: 'project_log' (default; supports ingest and read rules) or 'dataset' (read rules only).<br/>
        /// Default Value: project_log
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restrict_object_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PutProtectedFieldPolicyRequestRestrictObjectTypeJsonConverter))]
        public global::Braintrust.PutProtectedFieldPolicyRequestRestrictObjectType? RestrictObjectType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Braintrust.OneOf<global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1, global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant2>> Rules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutProtectedFieldPolicyRequest" /> class.
        /// </summary>
        /// <param name="scopeObjectType">
        /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
        /// </param>
        /// <param name="scopeObjectId">
        /// UUID of the organization or project that owns the policy.
        /// </param>
        /// <param name="rules"></param>
        /// <param name="restrictObjectType">
        /// Object type the policy applies to: 'project_log' (default; supports ingest and read rules) or 'dataset' (read rules only).<br/>
        /// Default Value: project_log
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutProtectedFieldPolicyRequest(
            global::Braintrust.PutProtectedFieldPolicyRequestScopeObjectType scopeObjectType,
            global::System.Guid scopeObjectId,
            global::System.Collections.Generic.IList<global::Braintrust.OneOf<global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1, global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant2>> rules,
            global::Braintrust.PutProtectedFieldPolicyRequestRestrictObjectType? restrictObjectType)
        {
            this.ScopeObjectType = scopeObjectType;
            this.ScopeObjectId = scopeObjectId;
            this.RestrictObjectType = restrictObjectType;
            this.Rules = rules ?? throw new global::System.ArgumentNullException(nameof(rules));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutProtectedFieldPolicyRequest" /> class.
        /// </summary>
        public PutProtectedFieldPolicyRequest()
        {
        }

    }
}