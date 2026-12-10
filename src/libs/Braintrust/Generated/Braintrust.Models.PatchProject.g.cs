
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchProject
    {
        /// <summary>
        /// Name of the project
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// Project settings. Patch operations replace all settings, so make sure you include all settings you want to keep.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("settings")]
        public global::Braintrust.PatchProjectSettings? Settings { get; set; }

        /// <summary>
        /// Lowest severity that starts an investigation when a Pattern opens or reopens. Send this field on its own. Set it to null to disable automatic investigations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern_auto_investigate_min_severity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PatchProjectPatternAutoInvestigateMinSeverityJsonConverter))]
        public global::Braintrust.PatchProjectPatternAutoInvestigateMinSeverity? PatternAutoInvestigateMinSeverity { get; set; }

        /// <summary>
        /// When provided, patch only settings.user_id_fields or settings.session_id_fields and preserve other settings. True initializes an unset field; false explicitly overrides or clears it. Initialization requires one field path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("only_if_unset")]
        public bool? OnlyIfUnset { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchProject" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the project
        /// </param>
        /// <param name="description"></param>
        /// <param name="userId"></param>
        /// <param name="settings">
        /// Project settings. Patch operations replace all settings, so make sure you include all settings you want to keep.
        /// </param>
        /// <param name="patternAutoInvestigateMinSeverity">
        /// Lowest severity that starts an investigation when a Pattern opens or reopens. Send this field on its own. Set it to null to disable automatic investigations.
        /// </param>
        /// <param name="onlyIfUnset">
        /// When provided, patch only settings.user_id_fields or settings.session_id_fields and preserve other settings. True initializes an unset field; false explicitly overrides or clears it. Initialization requires one field path.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchProject(
            string? name,
            string? description,
            string? userId,
            global::Braintrust.PatchProjectSettings? settings,
            global::Braintrust.PatchProjectPatternAutoInvestigateMinSeverity? patternAutoInvestigateMinSeverity,
            bool? onlyIfUnset)
        {
            this.Name = name;
            this.Description = description;
            this.UserId = userId;
            this.Settings = settings;
            this.PatternAutoInvestigateMinSeverity = patternAutoInvestigateMinSeverity;
            this.OnlyIfUnset = onlyIfUnset;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchProject" /> class.
        /// </summary>
        public PatchProject()
        {
        }

    }
}