
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateIngestKeyRequestPolicyByteRateUnit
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
    public static class UpdateIngestKeyRequestPolicyByteRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateIngestKeyRequestPolicyByteRateUnit value)
        {
            return value switch
            {
                UpdateIngestKeyRequestPolicyByteRateUnit.Hour => "hour",
                UpdateIngestKeyRequestPolicyByteRateUnit.Minute => "minute",
                UpdateIngestKeyRequestPolicyByteRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateIngestKeyRequestPolicyByteRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => UpdateIngestKeyRequestPolicyByteRateUnit.Hour,
                "minute" => UpdateIngestKeyRequestPolicyByteRateUnit.Minute,
                "second" => UpdateIngestKeyRequestPolicyByteRateUnit.Second,
                _ => null,
            };
        }
    }
}