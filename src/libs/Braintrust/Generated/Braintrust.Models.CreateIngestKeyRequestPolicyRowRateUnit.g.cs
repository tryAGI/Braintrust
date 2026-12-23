
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateIngestKeyRequestPolicyRowRateUnit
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
    public static class CreateIngestKeyRequestPolicyRowRateUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateIngestKeyRequestPolicyRowRateUnit value)
        {
            return value switch
            {
                CreateIngestKeyRequestPolicyRowRateUnit.Hour => "hour",
                CreateIngestKeyRequestPolicyRowRateUnit.Minute => "minute",
                CreateIngestKeyRequestPolicyRowRateUnit.Second => "second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateIngestKeyRequestPolicyRowRateUnit? ToEnum(string value)
        {
            return value switch
            {
                "hour" => CreateIngestKeyRequestPolicyRowRateUnit.Hour,
                "minute" => CreateIngestKeyRequestPolicyRowRateUnit.Minute,
                "second" => CreateIngestKeyRequestPolicyRowRateUnit.Second,
                _ => null,
            };
        }
    }
}