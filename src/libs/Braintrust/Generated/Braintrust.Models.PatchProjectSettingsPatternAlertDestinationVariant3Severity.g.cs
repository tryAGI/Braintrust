
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProjectSettingsPatternAlertDestinationVariant3Severity
    {
        /// <summary>
        ///
        /// </summary>
        Critical,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Info,
        /// <summary>
        ///
        /// </summary>
        Warning,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProjectSettingsPatternAlertDestinationVariant3SeverityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProjectSettingsPatternAlertDestinationVariant3Severity value)
        {
            return value switch
            {
                PatchProjectSettingsPatternAlertDestinationVariant3Severity.Critical => "critical",
                PatchProjectSettingsPatternAlertDestinationVariant3Severity.Error => "error",
                PatchProjectSettingsPatternAlertDestinationVariant3Severity.Info => "info",
                PatchProjectSettingsPatternAlertDestinationVariant3Severity.Warning => "warning",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProjectSettingsPatternAlertDestinationVariant3Severity? ToEnum(string value)
        {
            return value switch
            {
                "critical" => PatchProjectSettingsPatternAlertDestinationVariant3Severity.Critical,
                "error" => PatchProjectSettingsPatternAlertDestinationVariant3Severity.Error,
                "info" => PatchProjectSettingsPatternAlertDestinationVariant3Severity.Info,
                "warning" => PatchProjectSettingsPatternAlertDestinationVariant3Severity.Warning,
                _ => null,
            };
        }
    }
}