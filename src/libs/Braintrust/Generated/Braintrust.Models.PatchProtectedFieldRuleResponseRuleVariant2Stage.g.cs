
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProtectedFieldRuleResponseRuleVariant2Stage
    {
        /// <summary>
        ///
        /// </summary>
        Read,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleResponseRuleVariant2StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleResponseRuleVariant2Stage value)
        {
            return value switch
            {
                PatchProtectedFieldRuleResponseRuleVariant2Stage.Read => "read",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleResponseRuleVariant2Stage? ToEnum(string value)
        {
            return value switch
            {
                "read" => PatchProtectedFieldRuleResponseRuleVariant2Stage.Read,
                _ => null,
            };
        }
    }
}