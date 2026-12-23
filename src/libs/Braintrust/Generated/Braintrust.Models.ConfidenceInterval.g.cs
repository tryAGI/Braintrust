
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Confidence interval for the mean score
    /// </summary>
    public sealed partial class ConfidenceInterval
    {
        /// <summary>
        /// Lower bound of the confidence interval
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("low")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Low { get; set; }

        /// <summary>
        /// Upper bound of the confidence interval
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("high")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double High { get; set; }

        /// <summary>
        /// Half-width (margin of error) of the confidence interval
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("half_width")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double HalfWidth { get; set; }

        /// <summary>
        /// Confidence level (e.g. 0.95 for a 95% confidence interval)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("level")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Level { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfidenceInterval" /> class.
        /// </summary>
        /// <param name="low">
        /// Lower bound of the confidence interval
        /// </param>
        /// <param name="high">
        /// Upper bound of the confidence interval
        /// </param>
        /// <param name="halfWidth">
        /// Half-width (margin of error) of the confidence interval
        /// </param>
        /// <param name="level">
        /// Confidence level (e.g. 0.95 for a 95% confidence interval)
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConfidenceInterval(
            double low,
            double high,
            double halfWidth,
            double level)
        {
            this.Low = low;
            this.High = high;
            this.HalfWidth = halfWidth;
            this.Level = level;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfidenceInterval" /> class.
        /// </summary>
        public ConfidenceInterval()
        {
        }

    }
}