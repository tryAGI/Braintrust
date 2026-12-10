
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProjectSettingsSpanFieldOrderItemLayoutVariant2
    {
        /// <summary>
        ///
        /// </summary>
        TwoColumn,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProjectSettingsSpanFieldOrderItemLayoutVariant2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProjectSettingsSpanFieldOrderItemLayoutVariant2 value)
        {
            return value switch
            {
                PatchProjectSettingsSpanFieldOrderItemLayoutVariant2.TwoColumn => "two_column",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProjectSettingsSpanFieldOrderItemLayoutVariant2? ToEnum(string value)
        {
            return value switch
            {
                "two_column" => PatchProjectSettingsSpanFieldOrderItemLayoutVariant2.TwoColumn,
                _ => null,
            };
        }
    }
}