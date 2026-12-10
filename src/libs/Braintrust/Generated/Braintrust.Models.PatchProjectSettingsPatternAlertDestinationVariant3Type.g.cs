
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The type of action to take
    /// </summary>
    public enum PatchProjectSettingsPatternAlertDestinationVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        Pagerduty,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProjectSettingsPatternAlertDestinationVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProjectSettingsPatternAlertDestinationVariant3Type value)
        {
            return value switch
            {
                PatchProjectSettingsPatternAlertDestinationVariant3Type.Pagerduty => "pagerduty",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProjectSettingsPatternAlertDestinationVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "pagerduty" => PatchProjectSettingsPatternAlertDestinationVariant3Type.Pagerduty,
                _ => null,
            };
        }
    }
}