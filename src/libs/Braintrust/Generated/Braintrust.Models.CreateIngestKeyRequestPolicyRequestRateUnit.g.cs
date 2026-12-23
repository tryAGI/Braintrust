
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateIngestKeyRequestPolicyRequestRateUnit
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
    public static class CreateIngestKeyRequestPolicyRequestRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateIngestKeyRequestPolicyRequestRateUnit value)
        {
            return value switch
            {
                CreateIngestKeyRequestPolicyRequestRateUnit.Hour => "hour",
                CreateIngestKeyRequestPolicyRequestRateUnit.Minute => "minute",
                CreateIngestKeyRequestPolicyRequestRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateIngestKeyRequestPolicyRequestRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => CreateIngestKeyRequestPolicyRequestRateUnit.Hour,
                "minute" => CreateIngestKeyRequestPolicyRequestRateUnit.Minute,
                "second" => CreateIngestKeyRequestPolicyRequestRateUnit.Second,
                _ => null,
            };
        }
    }
}