
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum DeleteIngestKeyResponsePolicyByteRateUnit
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
    public static class DeleteIngestKeyResponsePolicyByteRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteIngestKeyResponsePolicyByteRateUnit value)
        {
            return value switch
            {
                DeleteIngestKeyResponsePolicyByteRateUnit.Hour => "hour",
                DeleteIngestKeyResponsePolicyByteRateUnit.Minute => "minute",
                DeleteIngestKeyResponsePolicyByteRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteIngestKeyResponsePolicyByteRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => DeleteIngestKeyResponsePolicyByteRateUnit.Hour,
                "minute" => DeleteIngestKeyResponsePolicyByteRateUnit.Minute,
                "second" => DeleteIngestKeyResponsePolicyByteRateUnit.Second,
                _ => null,
            };
        }
    }
}