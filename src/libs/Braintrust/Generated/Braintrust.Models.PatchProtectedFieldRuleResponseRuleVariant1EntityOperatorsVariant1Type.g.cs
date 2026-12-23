
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Replace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type value)
        {
            return value switch
            {
                PatchProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type.Replace => "replace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "replace" => PatchProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type.Replace,
                _ => null,
            };
        }
    }
}