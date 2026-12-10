
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The type of action to take
    /// </summary>
    public enum PatchProjectSettingsPatternAlertDestinationVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Slack,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProjectSettingsPatternAlertDestinationVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProjectSettingsPatternAlertDestinationVariant2Type value)
        {
            return value switch
            {
                PatchProjectSettingsPatternAlertDestinationVariant2Type.Slack => "slack",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProjectSettingsPatternAlertDestinationVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "slack" => PatchProjectSettingsPatternAlertDestinationVariant2Type.Slack,
                _ => null,
            };
        }
    }
}