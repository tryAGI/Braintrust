
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateProtectedFieldRuleResponse
    {
        /// <summary>
        /// The object type that the ACL applies to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope_object_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.CreateProtectedFieldRuleResponseScopeObjectTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.CreateProtectedFieldRuleResponseScopeObjectType ScopeObjectType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope_object_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ScopeObjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restrict_object_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.AllOfJsonConverter<global::Braintrust.AclObjectType?, string>))]
        public global::Braintrust.AllOf<global::Braintrust.AclObjectType?, string>? RestrictObjectType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid OrgId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Braintrust.OneOf<global::Braintrust.CreateProtectedFieldRuleResponseRuleVariant1, global::Braintrust.CreateProtectedFieldRuleResponseRuleVariant2>> Rules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProtectedFieldRuleResponse" /> class.
        /// </summary>
        /// <param name="scopeObjectType">
        /// The object type that the ACL applies to
        /// </param>
        /// <param name="scopeObjectId"></param>
        /// <param name="id"></param>
        /// <param name="orgId"></param>
        /// <param name="rules"></param>
        /// <param name="restrictObjectType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateProtectedFieldRuleResponse(
            global::Braintrust.CreateProtectedFieldRuleResponseScopeObjectType scopeObjectType,
            global::System.Guid scopeObjectId,
            global::System.Guid id,
            global::System.Guid orgId,
            global::System.Collections.Generic.IList<global::Braintrust.OneOf<global::Braintrust.CreateProtectedFieldRuleResponseRuleVariant1, global::Braintrust.CreateProtectedFieldRuleResponseRuleVariant2>> rules,
            global::Braintrust.AllOf<global::Braintrust.AclObjectType?, string>? restrictObjectType)
        {
            this.ScopeObjectType = scopeObjectType;
            this.ScopeObjectId = scopeObjectId;
            this.RestrictObjectType = restrictObjectType;
            this.Id = id;
            this.OrgId = orgId;
            this.Rules = rules ?? throw new global::System.ArgumentNullException(nameof(rules));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProtectedFieldRuleResponse" /> class.
        /// </summary>
        public CreateProtectedFieldRuleResponse()
        {
        }

    }
}