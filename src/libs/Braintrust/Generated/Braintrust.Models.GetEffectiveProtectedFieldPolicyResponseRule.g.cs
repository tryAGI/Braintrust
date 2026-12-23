
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEffectiveProtectedFieldPolicyResponseRule
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid PolicyId { get; set; }

        /// <summary>
        /// The object type that the ACL applies to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope_object_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType ScopeObjectType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restrict_object_type")]
        public global::Braintrust.AclObjectType? RestrictObjectType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.GetEffectiveProtectedFieldPolicyResponseRuleActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.GetEffectiveProtectedFieldPolicyResponseRuleAction Action { get; set; }

        /// <summary>
        /// Human-readable rule name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Expression language version (1).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expression_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ExpressionVersion { get; set; }

        /// <summary>
        /// Field paths to protect as arrays of keys or array indexes, starting with one of: input, output, expected, error, metadata, comments, context. Example: [["input"], ["metadata", "email"]].
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field_paths")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>> FieldPaths { get; set; }

        /// <summary>
        /// Optional field paths excluded from this rule (same path format as field_paths).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("excluded_field_paths")]
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>>? ExcludedFieldPaths { get; set; }

        /// <summary>
        /// Condition expression controlling when the rule applies. For ingest rules, defaults to "true" and supports row, partition, principal, and credential fields. For read rules, required and supports "true", principal.user_id / principal.group_ids checks, and comparisons on row fields such as row.metadata.env == "prod" or row.created &lt; now() - days(30). A read rule with row comparisons protects its fields only on the rows that match.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protect_when")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProtectWhen { get; set; }

        /// <summary>
        /// Optional read-stage condition expression exempting matching readers or rows from the rule, using principal.user_id, principal.group_ids, or row fields. Pass null on update to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_when")]
        public string? AllowWhen { get; set; }

        /// <summary>
        /// PII entity types to detect and redact (required when action is 'redact'; omit or null when action is 'hide'). Valid values: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date. Catch-all values (person, address, government_id, bank_account, payment_card) expand to their subtypes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entity_types")]
        public global::System.Collections.Generic.IList<string>? EntityTypes { get; set; }

        /// <summary>
        /// Optional case-insensitive allowlist of values to never redact (redact rules only).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_values")]
        public global::System.Collections.Generic.IList<string>? AllowedValues { get; set; }

        /// <summary>
        /// Optional PII detection confidence threshold in [0, 1] (default 0.9; lower values redact more aggressively). Only valid when action is 'redact'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        public double? Threshold { get; set; }

        /// <summary>
        /// Optional per-entity ingest redaction operators (keys are entity types or 'DEFAULT'), mapping to { type: 'replace' } or { type: 'hash', salt?: '&lt;16-256 chars&gt;' }. Only valid on ingest redact rules.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entity_operators")]
        public object? EntityOperators { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEffectiveProtectedFieldPolicyResponseRule" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="policyId"></param>
        /// <param name="scopeObjectType">
        /// The object type that the ACL applies to
        /// </param>
        /// <param name="action"></param>
        /// <param name="name">
        /// Human-readable rule name.
        /// </param>
        /// <param name="expressionVersion">
        /// Expression language version (1).
        /// </param>
        /// <param name="fieldPaths">
        /// Field paths to protect as arrays of keys or array indexes, starting with one of: input, output, expected, error, metadata, comments, context. Example: [["input"], ["metadata", "email"]].
        /// </param>
        /// <param name="protectWhen">
        /// Condition expression controlling when the rule applies. For ingest rules, defaults to "true" and supports row, partition, principal, and credential fields. For read rules, required and supports "true", principal.user_id / principal.group_ids checks, and comparisons on row fields such as row.metadata.env == "prod" or row.created &lt; now() - days(30). A read rule with row comparisons protects its fields only on the rows that match.
        /// </param>
        /// <param name="restrictObjectType"></param>
        /// <param name="excludedFieldPaths">
        /// Optional field paths excluded from this rule (same path format as field_paths).
        /// </param>
        /// <param name="allowWhen">
        /// Optional read-stage condition expression exempting matching readers or rows from the rule, using principal.user_id, principal.group_ids, or row fields. Pass null on update to clear.
        /// </param>
        /// <param name="entityTypes">
        /// PII entity types to detect and redact (required when action is 'redact'; omit or null when action is 'hide'). Valid values: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date. Catch-all values (person, address, government_id, bank_account, payment_card) expand to their subtypes.
        /// </param>
        /// <param name="allowedValues">
        /// Optional case-insensitive allowlist of values to never redact (redact rules only).
        /// </param>
        /// <param name="threshold">
        /// Optional PII detection confidence threshold in [0, 1] (default 0.9; lower values redact more aggressively). Only valid when action is 'redact'.
        /// </param>
        /// <param name="entityOperators">
        /// Optional per-entity ingest redaction operators (keys are entity types or 'DEFAULT'), mapping to { type: 'replace' } or { type: 'hash', salt?: '&lt;16-256 chars&gt;' }. Only valid on ingest redact rules.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEffectiveProtectedFieldPolicyResponseRule(
            global::System.Guid id,
            global::System.Guid policyId,
            global::Braintrust.GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType scopeObjectType,
            global::Braintrust.GetEffectiveProtectedFieldPolicyResponseRuleAction action,
            string name,
            double expressionVersion,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>> fieldPaths,
            string protectWhen,
            global::Braintrust.AclObjectType? restrictObjectType,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>>? excludedFieldPaths,
            string? allowWhen,
            global::System.Collections.Generic.IList<string>? entityTypes,
            global::System.Collections.Generic.IList<string>? allowedValues,
            double? threshold,
            object? entityOperators)
        {
            this.Id = id;
            this.PolicyId = policyId;
            this.ScopeObjectType = scopeObjectType;
            this.RestrictObjectType = restrictObjectType;
            this.Action = action;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ExpressionVersion = expressionVersion;
            this.FieldPaths = fieldPaths ?? throw new global::System.ArgumentNullException(nameof(fieldPaths));
            this.ExcludedFieldPaths = excludedFieldPaths;
            this.ProtectWhen = protectWhen ?? throw new global::System.ArgumentNullException(nameof(protectWhen));
            this.AllowWhen = allowWhen;
            this.EntityTypes = entityTypes;
            this.AllowedValues = allowedValues;
            this.Threshold = threshold;
            this.EntityOperators = entityOperators;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEffectiveProtectedFieldPolicyResponseRule" /> class.
        /// </summary>
        public GetEffectiveProtectedFieldPolicyResponseRule()
        {
        }

    }
}