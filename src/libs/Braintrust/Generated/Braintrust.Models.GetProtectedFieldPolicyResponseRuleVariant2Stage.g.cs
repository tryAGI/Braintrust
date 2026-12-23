
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum GetProtectedFieldPolicyResponseRuleVariant2Stage
    {
        /// <summary>
        ///
        /// </summary>
        Read,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetProtectedFieldPolicyResponseRuleVariant2StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProtectedFieldPolicyResponseRuleVariant2Stage value)
        {
            return value switch
            {
                GetProtectedFieldPolicyResponseRuleVariant2Stage.Read => "read",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProtectedFieldPolicyResponseRuleVariant2Stage? ToEnum(string value)
        {
            return value switch
            {
                "read" => GetProtectedFieldPolicyResponseRuleVariant2Stage.Read,
                _ => null,
            };
        }
    }
}