
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateIngestKeyRequestPolicyRequestRateUnit
    {
        /// <summary>
        ///
        /// </summary>
        Hour,
        /// <summary>
        ///
        /// </summary>
        Minute,
        /// <summary>
        ///
        /// </summary>
        Second,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateIngestKeyRequestPolicyRequestRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateIngestKeyRequestPolicyRequestRateUnit value)
        {
            return value switch
            {
                UpdateIngestKeyRequestPolicyRequestRateUnit.Hour => "hour",
                UpdateIngestKeyRequestPolicyRequestRateUnit.Minute => "minute",
                UpdateIngestKeyRequestPolicyRequestRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateIngestKeyRequestPolicyRequestRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => UpdateIngestKeyRequestPolicyRequestRateUnit.Hour,
                "minute" => UpdateIngestKeyRequestPolicyRequestRateUnit.Minute,
                "second" => UpdateIngestKeyRequestPolicyRequestRateUnit.Second,
                _ => null,
            };
        }
    }
}