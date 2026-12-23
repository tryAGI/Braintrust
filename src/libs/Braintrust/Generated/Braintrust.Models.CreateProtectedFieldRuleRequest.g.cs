
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateProtectedFieldRuleRequest
    {
        /// <summary>
        /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope_object_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.CreateProtectedFieldRuleRequestScopeObjectTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.CreateProtectedFieldRuleRequestScopeObjectType ScopeObjectType { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.CreateProtectedFieldRuleRequestRestrictObjectTypeJsonConverter))]
        public global::Braintrust.CreateProtectedFieldRuleRequestRestrictObjectType? RestrictObjectType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rule")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.OneOfJsonConverter<global::Braintrust.CreateProtectedFieldRuleRequestRuleVariant1, global::Braintrust.CreateProtectedFieldRuleRequestRuleVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.OneOf<global::Braintrust.CreateProtectedFieldRuleRequestRuleVariant1, global::Braintrust.CreateProtectedFieldRuleRequestRuleVariant2> Rule { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProtectedFieldRuleRequest" /> class.
        /// </summary>
        /// <param name="scopeObjectType">
        /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
        /// </param>
        /// <param name="scopeObjectId">
        /// UUID of the organization or project that owns the policy.
        /// </param>
        /// <param name="rule"></param>
        /// <param name="restrictObjectType">
        /// Object type the policy applies to: 'project_log' (default; supports ingest and read rules) or 'dataset' (read rules only).<br/>
        /// Default Value: project_log
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateProtectedFieldRuleRequest(
            global::Braintrust.CreateProtectedFieldRuleRequestScopeObjectType scopeObjectType,
            global::System.Guid scopeObjectId,
            global::Braintrust.OneOf<global::Braintrust.CreateProtectedFieldRuleRequestRuleVariant1, global::Braintrust.CreateProtectedFieldRuleRequestRuleVariant2> rule,
            global::Braintrust.CreateProtectedFieldRuleRequestRestrictObjectType? restrictObjectType)
        {
            this.ScopeObjectType = scopeObjectType;
            this.ScopeObjectId = scopeObjectId;
            this.RestrictObjectType = restrictObjectType;
            this.Rule = rule;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProtectedFieldRuleRequest" /> class.
        /// </summary>
        public CreateProtectedFieldRuleRequest()
        {
        }

    }
}