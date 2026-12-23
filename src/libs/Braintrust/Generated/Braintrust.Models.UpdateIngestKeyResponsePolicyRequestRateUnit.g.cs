
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateIngestKeyResponsePolicyRequestRateUnit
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
    public static class UpdateIngestKeyResponsePolicyRequestRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateIngestKeyResponsePolicyRequestRateUnit value)
        {
            return value switch
            {
                UpdateIngestKeyResponsePolicyRequestRateUnit.Hour => "hour",
                UpdateIngestKeyResponsePolicyRequestRateUnit.Minute => "minute",
                UpdateIngestKeyResponsePolicyRequestRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateIngestKeyResponsePolicyRequestRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => UpdateIngestKeyResponsePolicyRequestRateUnit.Hour,
                "minute" => UpdateIngestKeyResponsePolicyRequestRateUnit.Minute,
                "second" => UpdateIngestKeyResponsePolicyRequestRateUnit.Second,
                _ => null,
            };
        }
    }
}