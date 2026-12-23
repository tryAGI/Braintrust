
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProtectedFieldRuleRequestEntityOperatorsVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Hash,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleRequestEntityOperatorsVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleRequestEntityOperatorsVariant2Type value)
        {
            return value switch
            {
                PatchProtectedFieldRuleRequestEntityOperatorsVariant2Type.Hash => "hash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleRequestEntityOperatorsVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "hash" => PatchProtectedFieldRuleRequestEntityOperatorsVariant2Type.Hash,
                _ => null,
            };
        }
    }
}