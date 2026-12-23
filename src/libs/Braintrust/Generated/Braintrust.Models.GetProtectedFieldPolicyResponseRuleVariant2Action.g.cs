
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum GetProtectedFieldPolicyResponseRuleVariant2Action
    {
        /// <summary>
        ///
        /// </summary>
        Hide,
        /// <summary>
        ///
        /// </summary>
        Redact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetProtectedFieldPolicyResponseRuleVariant2ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProtectedFieldPolicyResponseRuleVariant2Action value)
        {
            return value switch
            {
                GetProtectedFieldPolicyResponseRuleVariant2Action.Hide => "hide",
                GetProtectedFieldPolicyResponseRuleVariant2Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProtectedFieldPolicyResponseRuleVariant2Action? ToEnum(string value)
        {
            return value switch
            {
                "hide" => GetProtectedFieldPolicyResponseRuleVariant2Action.Hide,
                "redact" => GetProtectedFieldPolicyResponseRuleVariant2Action.Redact,
                _ => null,
            };
        }
    }
}