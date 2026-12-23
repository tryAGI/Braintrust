
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Replace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type value)
        {
            return value switch
            {
                PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type.Replace => "replace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "replace" => PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant1Type.Replace,
                _ => null,
            };
        }
    }
}