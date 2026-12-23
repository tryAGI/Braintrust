
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchProtectedFieldRuleRequest
    {
        /// <summary>
        /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope_object_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PatchProtectedFieldRuleRequestScopeObjectTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectType ScopeObjectType { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PatchProtectedFieldRuleRequestRestrictObjectTypeJsonConverter))]
        public global::Braintrust.PatchProtectedFieldRuleRequestRestrictObjectType? RestrictObjectType { get; set; }

        /// <summary>
        /// Human-readable rule name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expression_version")]
        public double? ExpressionVersion { get; set; }

        /// <summary>
        /// Field paths to protect as arrays of keys or array indexes, starting with one of: input, output, expected, error, metadata, comments, context. Example: [["input"], ["metadata", "email"]].
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field_paths")]
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>>? FieldPaths { get; set; }

        /// <summary>
        /// Optional field paths excluded from this rule (same path format as field_paths).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("excluded_field_paths")]
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>>? ExcludedFieldPaths { get; set; }

        /// <summary>
        /// Condition expression controlling when the rule applies. For ingest rules, defaults to "true" and supports row, partition, principal, and credential fields. For read rules, required and supports "true", principal.user_id / principal.group_ids checks, and comparisons on row fields such as row.metadata.env == "prod" or row.created &lt; now() - days(30). A read rule with row comparisons protects its fields only on the rows that match.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protect_when")]
        public string? ProtectWhen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stage")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PatchProtectedFieldRuleRequestStageJsonConverter))]
        public global::Braintrust.PatchProtectedFieldRuleRequestStage? Stage { get; set; }

        /// <summary>
        /// Action to take: 'redact' (ingest and read) or 'hide' (read only).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PatchProtectedFieldRuleRequestActionJsonConverter))]
        public global::Braintrust.PatchProtectedFieldRuleRequestAction? Action { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchProtectedFieldRuleRequest" /> class.
        /// </summary>
        /// <param name="scopeObjectType">
        /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
        /// </param>
        /// <param name="scopeObjectId">
        /// UUID of the organization or project that owns the policy.
        /// </param>
        /// <param name="restrictObjectType">
        /// Object type the policy applies to: 'project_log' (default; supports ingest and read rules) or 'dataset' (read rules only).<br/>
        /// Default Value: project_log
        /// </param>
        /// <param name="name">
        /// Human-readable rule name.
        /// </param>
        /// <param name="expressionVersion"></param>
        /// <param name="fieldPaths">
        /// Field paths to protect as arrays of keys or array indexes, starting with one of: input, output, expected, error, metadata, comments, context. Example: [["input"], ["metadata", "email"]].
        /// </param>
        /// <param name="excludedFieldPaths">
        /// Optional field paths excluded from this rule (same path format as field_paths).
        /// </param>
        /// <param name="protectWhen">
        /// Condition expression controlling when the rule applies. For ingest rules, defaults to "true" and supports row, partition, principal, and credential fields. For read rules, required and supports "true", principal.user_id / principal.group_ids checks, and comparisons on row fields such as row.metadata.env == "prod" or row.created &lt; now() - days(30). A read rule with row comparisons protects its fields only on the rows that match.
        /// </param>
        /// <param name="stage"></param>
        /// <param name="action">
        /// Action to take: 'redact' (ingest and read) or 'hide' (read only).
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
        /// <param name="enabled"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchProtectedFieldRuleRequest(
            global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectType scopeObjectType,
            global::System.Guid scopeObjectId,
            global::Braintrust.PatchProtectedFieldRuleRequestRestrictObjectType? restrictObjectType,
            string? name,
            double? expressionVersion,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>>? fieldPaths,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>>? excludedFieldPaths,
            string? protectWhen,
            global::Braintrust.PatchProtectedFieldRuleRequestStage? stage,
            global::Braintrust.PatchProtectedFieldRuleRequestAction? action,
            string? allowWhen,
            global::System.Collections.Generic.IList<string>? entityTypes,
            global::System.Collections.Generic.IList<string>? allowedValues,
            double? threshold,
            object? entityOperators,
            bool? enabled)
        {
            this.ScopeObjectType = scopeObjectType;
            this.ScopeObjectId = scopeObjectId;
            this.RestrictObjectType = restrictObjectType;
            this.Name = name;
            this.ExpressionVersion = expressionVersion;
            this.FieldPaths = fieldPaths;
            this.ExcludedFieldPaths = excludedFieldPaths;
            this.ProtectWhen = protectWhen;
            this.Stage = stage;
            this.Action = action;
            this.AllowWhen = allowWhen;
            this.EntityTypes = entityTypes;
            this.AllowedValues = allowedValues;
            this.Threshold = threshold;
            this.EntityOperators = entityOperators;
            this.Enabled = enabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchProtectedFieldRuleRequest" /> class.
        /// </summary>
        public PatchProtectedFieldRuleRequest()
        {
        }

    }
}