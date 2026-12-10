
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Lowest severity that starts an investigation when a Pattern opens or reopens. Send this field on its own. Set it to null to disable automatic investigations.
    /// </summary>
    public enum PatchProjectPatternAutoInvestigateMinSeverity
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Medium,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProjectPatternAutoInvestigateMinSeverityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProjectPatternAutoInvestigateMinSeverity value)
        {
            return value switch
            {
                PatchProjectPatternAutoInvestigateMinSeverity.High => "high",
                PatchProjectPatternAutoInvestigateMinSeverity.Low => "low",
                PatchProjectPatternAutoInvestigateMinSeverity.Medium => "medium",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProjectPatternAutoInvestigateMinSeverity? ToEnum(string value)
        {
            return value switch
            {
                "high" => PatchProjectPatternAutoInvestigateMinSeverity.High,
                "low" => PatchProjectPatternAutoInvestigateMinSeverity.Low,
                "medium" => PatchProjectPatternAutoInvestigateMinSeverity.Medium,
                _ => null,
            };
        }
    }
}