
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Hash,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type value)
        {
            return value switch
            {
                CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type.Hash => "hash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "hash" => CreateProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type.Hash,
                _ => null,
            };
        }
    }
}