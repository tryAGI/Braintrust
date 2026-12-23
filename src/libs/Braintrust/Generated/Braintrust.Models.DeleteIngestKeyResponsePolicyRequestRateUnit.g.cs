
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum DeleteIngestKeyResponsePolicyRequestRateUnit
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
    public static class DeleteIngestKeyResponsePolicyRequestRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteIngestKeyResponsePolicyRequestRateUnit value)
        {
            return value switch
            {
                DeleteIngestKeyResponsePolicyRequestRateUnit.Hour => "hour",
                DeleteIngestKeyResponsePolicyRequestRateUnit.Minute => "minute",
                DeleteIngestKeyResponsePolicyRequestRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteIngestKeyResponsePolicyRequestRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => DeleteIngestKeyResponsePolicyRequestRateUnit.Hour,
                "minute" => DeleteIngestKeyResponsePolicyRequestRateUnit.Minute,
                "second" => DeleteIngestKeyResponsePolicyRequestRateUnit.Second,
                _ => null,
            };
        }
    }
}