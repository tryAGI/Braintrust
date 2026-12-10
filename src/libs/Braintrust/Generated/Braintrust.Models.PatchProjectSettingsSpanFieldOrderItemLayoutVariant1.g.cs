
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProjectSettingsSpanFieldOrderItemLayoutVariant1
    {
        /// <summary>
        ///
        /// </summary>
        Full,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProjectSettingsSpanFieldOrderItemLayoutVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProjectSettingsSpanFieldOrderItemLayoutVariant1 value)
        {
            return value switch
            {
                PatchProjectSettingsSpanFieldOrderItemLayoutVariant1.Full => "full",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProjectSettingsSpanFieldOrderItemLayoutVariant1? ToEnum(string value)
        {
            return value switch
            {
                "full" => PatchProjectSettingsSpanFieldOrderItemLayoutVariant1.Full,
                _ => null,
            };
        }
    }
}