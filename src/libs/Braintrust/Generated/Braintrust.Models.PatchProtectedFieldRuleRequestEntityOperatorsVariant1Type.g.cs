
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProtectedFieldRuleRequestEntityOperatorsVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Replace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleRequestEntityOperatorsVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleRequestEntityOperatorsVariant1Type value)
        {
            return value switch
            {
                PatchProtectedFieldRuleRequestEntityOperatorsVariant1Type.Replace => "replace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleRequestEntityOperatorsVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "replace" => PatchProtectedFieldRuleRequestEntityOperatorsVariant1Type.Replace,
                _ => null,
            };
        }
    }
}