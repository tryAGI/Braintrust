
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateIngestKeyRequestPolicy
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_domains")]
        public global::System.Collections.Generic.IList<string>? AllowedDomains { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_rate")]
        public global::Braintrust.CreateIngestKeyRequestPolicyRequestRate? RequestRate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byte_rate")]
        public global::Braintrust.CreateIngestKeyRequestPolicyByteRate? ByteRate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("row_rate")]
        public global::Braintrust.CreateIngestKeyRequestPolicyRowRate? RowRate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_request_bytes")]
        public int? MaxRequestBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_batch_rows")]
        public int? MaxBatchRows { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateIngestKeyRequestPolicy" /> class.
        /// </summary>
        /// <param name="allowedDomains"></param>
        /// <param name="requestRate"></param>
        /// <param name="byteRate"></param>
        /// <param name="rowRate"></param>
        /// <param name="maxRequestBytes"></param>
        /// <param name="maxBatchRows"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateIngestKeyRequestPolicy(
            global::System.Collections.Generic.IList<string>? allowedDomains,
            global::Braintrust.CreateIngestKeyRequestPolicyRequestRate? requestRate,
            global::Braintrust.CreateIngestKeyRequestPolicyByteRate? byteRate,
            global::Braintrust.CreateIngestKeyRequestPolicyRowRate? rowRate,
            int? maxRequestBytes,
            int? maxBatchRows)
        {
            this.AllowedDomains = allowedDomains;
            this.RequestRate = requestRate;
            this.ByteRate = byteRate;
            this.RowRate = rowRate;
            this.MaxRequestBytes = maxRequestBytes;
            this.MaxBatchRows = maxBatchRows;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateIngestKeyRequestPolicy" /> class.
        /// </summary>
        public CreateIngestKeyRequestPolicy()
        {
        }

    }
}