
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum DeleteIngestKeyResponsePolicyRowRateUnit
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
    public static class DeleteIngestKeyResponsePolicyRowRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteIngestKeyResponsePolicyRowRateUnit value)
        {
            return value switch
            {
                DeleteIngestKeyResponsePolicyRowRateUnit.Hour => "hour",
                DeleteIngestKeyResponsePolicyRowRateUnit.Minute => "minute",
                DeleteIngestKeyResponsePolicyRowRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteIngestKeyResponsePolicyRowRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => DeleteIngestKeyResponsePolicyRowRateUnit.Hour,
                "minute" => DeleteIngestKeyResponsePolicyRowRateUnit.Minute,
                "second" => DeleteIngestKeyResponsePolicyRowRateUnit.Second,
                _ => null,
            };
        }
    }
}