
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateIngestKeyRequestPolicyByteRateUnit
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
    public static class CreateIngestKeyRequestPolicyByteRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateIngestKeyRequestPolicyByteRateUnit value)
        {
            return value switch
            {
                CreateIngestKeyRequestPolicyByteRateUnit.Hour => "hour",
                CreateIngestKeyRequestPolicyByteRateUnit.Minute => "minute",
                CreateIngestKeyRequestPolicyByteRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateIngestKeyRequestPolicyByteRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => CreateIngestKeyRequestPolicyByteRateUnit.Hour,
                "minute" => CreateIngestKeyRequestPolicyByteRateUnit.Minute,
                "second" => CreateIngestKeyRequestPolicyByteRateUnit.Second,
                _ => null,
            };
        }
    }
}