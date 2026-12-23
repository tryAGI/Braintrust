#nullable enable

namespace Braintrust
{
    public partial interface IProtectedFieldsClient
    {
        /// <summary>
        /// Update protected field rule<br/>
        /// Partially update an existing protected field or PII redaction rule by ID. Omitted fields are unchanged; pass null for allow_when, entity_types, threshold, or entity_operators to clear them. Requires organization owner permissions and update access on the scope. Field paths must be arrays of keys or indexes starting with one of: input, output, expected, error, metadata, comments, context. Supported PII redaction entity types: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date.
        /// </summary>
        /// <param name="ruleId">
        /// Protected field rule ID
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.PatchProtectedFieldRuleResponse> PatchProtectedFieldRuleAsync(
            global::System.Guid ruleId,

            global::Braintrust.PatchProtectedFieldRuleRequest request,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update protected field rule<br/>
        /// Partially update an existing protected field or PII redaction rule by ID. Omitted fields are unchanged; pass null for allow_when, entity_types, threshold, or entity_operators to clear them. Requires organization owner permissions and update access on the scope. Field paths must be arrays of keys or indexes starting with one of: input, output, expected, error, metadata, comments, context. Supported PII redaction entity types: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date.
        /// </summary>
        /// <param name="ruleId">
        /// Protected field rule ID
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.PatchProtectedFieldRuleResponse>> PatchProtectedFieldRuleAsResponseAsync(
            global::System.Guid ruleId,

            global::Braintrust.PatchProtectedFieldRuleRequest request,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update protected field rule<br/>
        /// Partially update an existing protected field or PII redaction rule by ID. Omitted fields are unchanged; pass null for allow_when, entity_types, threshold, or entity_operators to clear them. Requires organization owner permissions and update access on the scope. Field paths must be arrays of keys or indexes starting with one of: input, output, expected, error, metadata, comments, context. Supported PII redaction entity types: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date.
        /// </summary>
        /// <param name="ruleId">
        /// Protected field rule ID
        /// </param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.PatchProtectedFieldRuleResponse> PatchProtectedFieldRuleAsync(
            global::System.Guid ruleId,
            global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectType scopeObjectType,
            global::System.Guid scopeObjectId,
            global::Braintrust.PatchProtectedFieldRuleRequestRestrictObjectType? restrictObjectType = default,
            string? name = default,
            double? expressionVersion = default,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>>? fieldPaths = default,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Braintrust.AnyOf<string, int?>>>? excludedFieldPaths = default,
            string? protectWhen = default,
            global::Braintrust.PatchProtectedFieldRuleRequestStage? stage = default,
            global::Braintrust.PatchProtectedFieldRuleRequestAction? action = default,
            string? allowWhen = default,
            global::System.Collections.Generic.IList<string>? entityTypes = default,
            global::System.Collections.Generic.IList<string>? allowedValues = default,
            double? threshold = default,
            object? entityOperators = default,
            bool? enabled = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}