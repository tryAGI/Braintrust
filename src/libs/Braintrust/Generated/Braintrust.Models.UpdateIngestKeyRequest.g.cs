
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateIngestKeyRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy")]
        public global::Braintrust.UpdateIngestKeyRequestPolicy? Policy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateIngestKeyRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="policy"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateIngestKeyRequest(
            string? name,
            global::Braintrust.UpdateIngestKeyRequestPolicy? policy)
        {
            this.Name = name;
            this.Policy = policy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateIngestKeyRequest" /> class.
        /// </summary>
        public UpdateIngestKeyRequest()
        {
        }

    }
}