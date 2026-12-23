
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateIngestKeyRequestPolicyRowRateUnit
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
    public static class UpdateIngestKeyRequestPolicyRowRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateIngestKeyRequestPolicyRowRateUnit value)
        {
            return value switch
            {
                UpdateIngestKeyRequestPolicyRowRateUnit.Hour => "hour",
                UpdateIngestKeyRequestPolicyRowRateUnit.Minute => "minute",
                UpdateIngestKeyRequestPolicyRowRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateIngestKeyRequestPolicyRowRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => UpdateIngestKeyRequestPolicyRowRateUnit.Hour,
                "minute" => UpdateIngestKeyRequestPolicyRowRateUnit.Minute,
                "second" => UpdateIngestKeyRequestPolicyRowRateUnit.Second,
                _ => null,
            };
        }
    }
}