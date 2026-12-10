
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The type of action to take
    /// </summary>
    public enum PatchProjectSettingsPatternAlertDestinationVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Webhook,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProjectSettingsPatternAlertDestinationVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProjectSettingsPatternAlertDestinationVariant1Type value)
        {
            return value switch
            {
                PatchProjectSettingsPatternAlertDestinationVariant1Type.Webhook => "webhook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProjectSettingsPatternAlertDestinationVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "webhook" => PatchProjectSettingsPatternAlertDestinationVariant1Type.Webhook,
                _ => null,
            };
        }
    }
}