
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum GetProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Replace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type value)
        {
            return value switch
            {
                GetProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type.Replace => "replace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "replace" => GetProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type.Replace,
                _ => null,
            };
        }
    }
}