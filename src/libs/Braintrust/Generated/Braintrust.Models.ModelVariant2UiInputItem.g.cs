
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelVariant2UiInputItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Path { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("component")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Braintrust.ModelVariant2UiInputItemComponent Component { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelVariant2UiInputItem" /> class.
        /// </summary>
        /// <param name="path"></param>
        /// <param name="component"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelVariant2UiInputItem(
            global::System.Collections.Generic.IList<string> path,
            global::Braintrust.ModelVariant2UiInputItemComponent component)
        {
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Component = component ?? throw new global::System.ArgumentNullException(nameof(component));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelVariant2UiInputItem" /> class.
        /// </summary>
        public ModelVariant2UiInputItem()
        {
        }

    }
}