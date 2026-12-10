
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchProjectSettingsSpanFieldOrderItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ObjectType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("column_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ColumnId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Position { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("layout")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.AnyOfJsonConverter<global::Braintrust.PatchProjectSettingsSpanFieldOrderItemLayoutVariant1?, global::Braintrust.PatchProjectSettingsSpanFieldOrderItemLayoutVariant2?>))]
        public global::Braintrust.AnyOf<global::Braintrust.PatchProjectSettingsSpanFieldOrderItemLayoutVariant1?, global::Braintrust.PatchProjectSettingsSpanFieldOrderItemLayoutVariant2?>? Layout { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchProjectSettingsSpanFieldOrderItem" /> class.
        /// </summary>
        /// <param name="objectType"></param>
        /// <param name="columnId"></param>
        /// <param name="position"></param>
        /// <param name="layout"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchProjectSettingsSpanFieldOrderItem(
            string objectType,
            string columnId,
            string position,
            global::Braintrust.AnyOf<global::Braintrust.PatchProjectSettingsSpanFieldOrderItemLayoutVariant1?, global::Braintrust.PatchProjectSettingsSpanFieldOrderItemLayoutVariant2?>? layout)
        {
            this.ObjectType = objectType ?? throw new global::System.ArgumentNullException(nameof(objectType));
            this.ColumnId = columnId ?? throw new global::System.ArgumentNullException(nameof(columnId));
            this.Position = position ?? throw new global::System.ArgumentNullException(nameof(position));
            this.Layout = layout;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchProjectSettingsSpanFieldOrderItem" /> class.
        /// </summary>
        public PatchProjectSettingsSpanFieldOrderItem()
        {
        }

    }
}