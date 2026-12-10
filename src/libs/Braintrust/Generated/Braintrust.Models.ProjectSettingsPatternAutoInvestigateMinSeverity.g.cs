
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Lowest severity that starts an investigation when a Pattern opens or reopens. Unset or null disables automatic investigations.
    /// </summary>
    public enum ProjectSettingsPatternAutoInvestigateMinSeverity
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
    public static class ProjectSettingsPatternAutoInvestigateMinSeverityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectSettingsPatternAutoInvestigateMinSeverity value)
        {
            return value switch
            {
                ProjectSettingsPatternAutoInvestigateMinSeverity.High => "high",
                ProjectSettingsPatternAutoInvestigateMinSeverity.Low => "low",
                ProjectSettingsPatternAutoInvestigateMinSeverity.Medium => "medium",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectSettingsPatternAutoInvestigateMinSeverity? ToEnum(string value)
        {
            return value switch
            {
                "high" => ProjectSettingsPatternAutoInvestigateMinSeverity.High,
                "low" => ProjectSettingsPatternAutoInvestigateMinSeverity.Low,
                "medium" => ProjectSettingsPatternAutoInvestigateMinSeverity.Medium,
                _ => null,
            };
        }
    }
}