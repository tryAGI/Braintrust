
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ViewOptionsMonitorViewOptionsOptions
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filterScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.ViewOptionsMonitorViewOptionsOptionsFilterScopeJsonConverter))]
        public global::Braintrust.ViewOptionsMonitorViewOptionsOptionsFilterScope? FilterScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spanType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.ViewOptionsMonitorViewOptionsOptionsSpanTypeJsonConverter))]
        public global::Braintrust.ViewOptionsMonitorViewOptionsOptionsSpanType? SpanType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rangeValue")]
        public string? RangeValue { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frameStart")]
        public string? FrameStart { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frameEnd")]
        public string? FrameEnd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetInterval")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.AnyOfJsonConverter<global::Braintrust.ViewOptionsMonitorViewOptionsOptionsTargetInterval?, int?>))]
        public global::Braintrust.AnyOf<global::Braintrust.ViewOptionsMonitorViewOptionsOptionsTargetInterval?, int?>? TargetInterval { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tzUTC")]
        public bool? TzUTC { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chartVisibility")]
        public global::System.Collections.Generic.Dictionary<string, bool>? ChartVisibility { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectId")]
        public string? ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.ViewOptionsMonitorViewOptionsOptionsTypeJsonConverter))]
        public global::Braintrust.ViewOptionsMonitorViewOptionsOptionsType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupBy")]
        public string? GroupBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ViewOptionsMonitorViewOptionsOptions" /> class.
        /// </summary>
        /// <param name="filterScope"></param>
        /// <param name="spanType"></param>
        /// <param name="rangeValue"></param>
        /// <param name="frameStart"></param>
        /// <param name="frameEnd"></param>
        /// <param name="targetInterval"></param>
        /// <param name="tzUTC"></param>
        /// <param name="chartVisibility"></param>
        /// <param name="projectId"></param>
        /// <param name="type"></param>
        /// <param name="groupBy"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ViewOptionsMonitorViewOptionsOptions(
            global::Braintrust.ViewOptionsMonitorViewOptionsOptionsFilterScope? filterScope,
            global::Braintrust.ViewOptionsMonitorViewOptionsOptionsSpanType? spanType,
            string? rangeValue,
            string? frameStart,
            string? frameEnd,
            global::Braintrust.AnyOf<global::Braintrust.ViewOptionsMonitorViewOptionsOptionsTargetInterval?, int?>? targetInterval,
            bool? tzUTC,
            global::System.Collections.Generic.Dictionary<string, bool>? chartVisibility,
            string? projectId,
            global::Braintrust.ViewOptionsMonitorViewOptionsOptionsType? type,
            string? groupBy)
        {
            this.FilterScope = filterScope;
            this.SpanType = spanType;
            this.RangeValue = rangeValue;
            this.FrameStart = frameStart;
            this.FrameEnd = frameEnd;
            this.TargetInterval = targetInterval;
            this.TzUTC = tzUTC;
            this.ChartVisibility = chartVisibility;
            this.ProjectId = projectId;
            this.Type = type;
            this.GroupBy = groupBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ViewOptionsMonitorViewOptionsOptions" /> class.
        /// </summary>
        public ViewOptionsMonitorViewOptionsOptions()
        {
        }

    }
}