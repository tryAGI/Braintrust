
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Hash,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type value)
        {
            return value switch
            {
                DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type.Hash => "hash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "hash" => DeleteProtectedFieldRuleResponseRuleVariant1EntityOperatorsVariant2Type.Hash,
                _ => null,
            };
        }
    }
}