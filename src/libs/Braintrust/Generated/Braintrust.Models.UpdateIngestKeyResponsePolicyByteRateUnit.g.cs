
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateIngestKeyResponsePolicyByteRateUnit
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
    public static class UpdateIngestKeyResponsePolicyByteRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateIngestKeyResponsePolicyByteRateUnit value)
        {
            return value switch
            {
                UpdateIngestKeyResponsePolicyByteRateUnit.Hour => "hour",
                UpdateIngestKeyResponsePolicyByteRateUnit.Minute => "minute",
                UpdateIngestKeyResponsePolicyByteRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateIngestKeyResponsePolicyByteRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => UpdateIngestKeyResponsePolicyByteRateUnit.Hour,
                "minute" => UpdateIngestKeyResponsePolicyByteRateUnit.Minute,
                "second" => UpdateIngestKeyResponsePolicyByteRateUnit.Second,
                _ => null,
            };
        }
    }
}