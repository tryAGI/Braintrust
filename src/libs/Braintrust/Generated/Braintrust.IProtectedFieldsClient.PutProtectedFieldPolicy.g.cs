#nullable enable

namespace Braintrust
{
    public partial interface IProtectedFieldsClient
    {
        /// <summary>
        /// Replace protected field policy<br/>
        /// Create or replace all protected field and PII redaction rules for a scope. Requires organization owner permissions and update access on the scope. Field paths must be arrays of keys or indexes starting with one of: input, output, expected, error, metadata, comments, context. Supported PII redaction entity types: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.PutProtectedFieldPolicyResponse> PutProtectedFieldPolicyAsync(

            global::Braintrust.PutProtectedFieldPolicyRequest request,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace protected field policy<br/>
        /// Create or replace all protected field and PII redaction rules for a scope. Requires organization owner permissions and update access on the scope. Field paths must be arrays of keys or indexes starting with one of: input, output, expected, error, metadata, comments, context. Supported PII redaction entity types: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.PutProtectedFieldPolicyResponse>> PutProtectedFieldPolicyAsResponseAsync(

            global::Braintrust.PutProtectedFieldPolicyRequest request,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace protected field policy<br/>
        /// Create or replace all protected field and PII redaction rules for a scope. Requires organization owner permissions and update access on the scope. Field paths must be arrays of keys or indexes starting with one of: input, output, expected, error, metadata, comments, context. Supported PII redaction entity types: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date.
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
        /// <param name="rules"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.PutProtectedFieldPolicyResponse> PutProtectedFieldPolicyAsync(
            global::Braintrust.PutProtectedFieldPolicyRequestScopeObjectType scopeObjectType,
            global::System.Guid scopeObjectId,
            global::System.Collections.Generic.IList<global::Braintrust.OneOf<global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1, global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant2>> rules,
            global::Braintrust.PutProtectedFieldPolicyRequestRestrictObjectType? restrictObjectType = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}