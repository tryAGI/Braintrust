
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Replace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type value)
        {
            return value switch
            {
                CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type.Replace => "replace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "replace" => CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant1Type.Replace,
                _ => null,
            };
        }
    }
}