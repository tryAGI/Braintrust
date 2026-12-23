
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum IngestKeyPolicyRequestRateUnit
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
    public static class IngestKeyPolicyRequestRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IngestKeyPolicyRequestRateUnit value)
        {
            return value switch
            {
                IngestKeyPolicyRequestRateUnit.Hour => "hour",
                IngestKeyPolicyRequestRateUnit.Minute => "minute",
                IngestKeyPolicyRequestRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IngestKeyPolicyRequestRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => IngestKeyPolicyRequestRateUnit.Hour,
                "minute" => IngestKeyPolicyRequestRateUnit.Minute,
                "second" => IngestKeyPolicyRequestRateUnit.Second,
                _ => null,
            };
        }
    }
}