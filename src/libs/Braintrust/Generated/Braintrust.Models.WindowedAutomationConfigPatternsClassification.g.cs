
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Answer pattern questions on new traces as they are logged. Off when unset.
    /// </summary>
    public sealed partial class WindowedAutomationConfigPatternsClassification
    {
        /// <summary>
        /// Dollars a day to aim for when answering pattern questions on new traces. Sets the sampling rate; not a hard cap
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_target_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double DailyTargetUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowedAutomationConfigPatternsClassification" /> class.
        /// </summary>
        /// <param name="dailyTargetUsd">
        /// Dollars a day to aim for when answering pattern questions on new traces. Sets the sampling rate; not a hard cap
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WindowedAutomationConfigPatternsClassification(
            double dailyTargetUsd)
        {
            this.DailyTargetUsd = dailyTargetUsd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowedAutomationConfigPatternsClassification" /> class.
        /// </summary>
        public WindowedAutomationConfigPatternsClassification()
        {
        }

    }
}