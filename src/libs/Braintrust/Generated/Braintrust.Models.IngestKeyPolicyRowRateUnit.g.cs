
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum IngestKeyPolicyRowRateUnit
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
    public static class IngestKeyPolicyRowRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IngestKeyPolicyRowRateUnit value)
        {
            return value switch
            {
                IngestKeyPolicyRowRateUnit.Hour => "hour",
                IngestKeyPolicyRowRateUnit.Minute => "minute",
                IngestKeyPolicyRowRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IngestKeyPolicyRowRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => IngestKeyPolicyRowRateUnit.Hour,
                "minute" => IngestKeyPolicyRowRateUnit.Minute,
                "second" => IngestKeyPolicyRowRateUnit.Second,
                _ => null,
            };
        }
    }
}