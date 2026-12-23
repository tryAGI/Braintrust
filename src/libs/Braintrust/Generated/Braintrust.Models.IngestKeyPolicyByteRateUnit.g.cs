
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum IngestKeyPolicyByteRateUnit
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
    public static class IngestKeyPolicyByteRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IngestKeyPolicyByteRateUnit value)
        {
            return value switch
            {
                IngestKeyPolicyByteRateUnit.Hour => "hour",
                IngestKeyPolicyByteRateUnit.Minute => "minute",
                IngestKeyPolicyByteRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IngestKeyPolicyByteRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => IngestKeyPolicyByteRateUnit.Hour,
                "minute" => IngestKeyPolicyByteRateUnit.Minute,
                "second" => IngestKeyPolicyByteRateUnit.Second,
                _ => null,
            };
        }
    }
}