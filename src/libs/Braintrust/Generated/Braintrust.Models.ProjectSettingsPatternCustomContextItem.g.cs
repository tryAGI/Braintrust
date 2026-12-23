
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProjectSettingsPatternCustomContextItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// SQL WHERE condition on project logs that selects the traces this instruction applies to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instruction")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instruction { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectSettingsPatternCustomContextItem" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="instruction"></param>
        /// <param name="filter">
        /// SQL WHERE condition on project logs that selects the traces this instruction applies to
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectSettingsPatternCustomContextItem(
            string name,
            string instruction,
            string? filter)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Filter = filter;
            this.Instruction = instruction ?? throw new global::System.ArgumentNullException(nameof(instruction));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectSettingsPatternCustomContextItem" /> class.
        /// </summary>
        public ProjectSettingsPatternCustomContextItem()
        {
        }

    }
}