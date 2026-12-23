#nullable enable

namespace Braintrust
{
    public partial interface IProtectedFieldsClient
    {
        /// <summary>
        /// Get effective protected field policy<br/>
        /// List all enabled protected field rules (inherited organization rules plus project rules) that apply to a project for a stage and object type. Requires organization owner permissions and update access on the scope. Field paths must be arrays of keys or indexes starting with one of: input, output, expected, error, metadata, comments, context. Supported PII redaction entity types: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date.
        /// </summary>
        /// <param name="projectId">
        /// UUID of the project to inspect effective rules for.
        /// </param>
        /// <param name="restrictObjectType">
        /// Object type the policy applies to: 'project_log' (default; supports ingest and read rules) or 'dataset' (read rules only).<br/>
        /// Default Value: project_log
        /// </param>
        /// <param name="stage">
        /// Policy stage to inspect: 'ingest' or 'read'.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.GetEffectiveProtectedFieldPolicyResponse> GetEffectiveProtectedFieldPolicyAsync(
            global::System.Guid projectId,
            global::Braintrust.GetEffectiveProtectedFieldPolicyStage stage,
            global::Braintrust.GetEffectiveProtectedFieldPolicyRestrictObjectType? restrictObjectType = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get effective protected field policy<br/>
        /// List all enabled protected field rules (inherited organization rules plus project rules) that apply to a project for a stage and object type. Requires organization owner permissions and update access on the scope. Field paths must be arrays of keys or indexes starting with one of: input, output, expected, error, metadata, comments, context. Supported PII redaction entity types: person, full_name, first_name, middle_name, last_name, email, phone_number, address, street_address, city, state_or_region, postal_code, country, government_id, national_id_number, passport_number, drivers_license_number, license_number, tax_id, tax_number, bank_account, payment_card, account_number, routing_number, iban, card_number, card_expiry, card_cvv, password, secret, api_key, access_token, recovery_code, username, ip_address, account_id, sensitive_account_id, date_of_birth, sensitive_date, document_date, expiration_date, transaction_date.
        /// </summary>
        /// <param name="projectId">
        /// UUID of the project to inspect effective rules for.
        /// </param>
        /// <param name="restrictObjectType">
        /// Object type the policy applies to: 'project_log' (default; supports ingest and read rules) or 'dataset' (read rules only).<br/>
        /// Default Value: project_log
        /// </param>
        /// <param name="stage">
        /// Policy stage to inspect: 'ingest' or 'read'.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.GetEffectiveProtectedFieldPolicyResponse>> GetEffectiveProtectedFieldPolicyAsResponseAsync(
            global::System.Guid projectId,
            global::Braintrust.GetEffectiveProtectedFieldPolicyStage stage,
            global::Braintrust.GetEffectiveProtectedFieldPolicyRestrictObjectType? restrictObjectType = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}