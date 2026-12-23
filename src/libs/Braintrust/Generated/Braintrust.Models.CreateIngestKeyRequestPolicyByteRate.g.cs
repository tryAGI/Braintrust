
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateIngestKeyRequestPolicyByteRate
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Limit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.CreateIngestKeyRequestPolicyByteRateUnitJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.CreateIngestKeyRequestPolicyByteRateUnit Unit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateIngestKeyRequestPolicyByteRate" /> class.
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="unit"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateIngestKeyRequestPolicyByteRate(
            int limit,
            global::Braintrust.CreateIngestKeyRequestPolicyByteRateUnit unit)
        {
            this.Limit = limit;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateIngestKeyRequestPolicyByteRate" /> class.
        /// </summary>
        public CreateIngestKeyRequestPolicyByteRate()
        {
        }

    }
}