
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateIngestKeyResponsePolicyRowRateUnit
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
    public static class UpdateIngestKeyResponsePolicyRowRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateIngestKeyResponsePolicyRowRateUnit value)
        {
            return value switch
            {
                UpdateIngestKeyResponsePolicyRowRateUnit.Hour => "hour",
                UpdateIngestKeyResponsePolicyRowRateUnit.Minute => "minute",
                UpdateIngestKeyResponsePolicyRowRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateIngestKeyResponsePolicyRowRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => UpdateIngestKeyResponsePolicyRowRateUnit.Hour,
                "minute" => UpdateIngestKeyResponsePolicyRowRateUnit.Minute,
                "second" => UpdateIngestKeyResponsePolicyRowRateUnit.Second,
                _ => null,
            };
        }
    }
}