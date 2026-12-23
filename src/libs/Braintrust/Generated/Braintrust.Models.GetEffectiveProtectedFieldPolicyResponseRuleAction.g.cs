
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum GetEffectiveProtectedFieldPolicyResponseRuleAction
    {
        /// <summary>
        ///
        /// </summary>
        Hide,
        /// <summary>
        ///
        /// </summary>
        Protect,
        /// <summary>
        ///
        /// </summary>
        Redact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetEffectiveProtectedFieldPolicyResponseRuleActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetEffectiveProtectedFieldPolicyResponseRuleAction value)
        {
            return value switch
            {
                GetEffectiveProtectedFieldPolicyResponseRuleAction.Hide => "hide",
                GetEffectiveProtectedFieldPolicyResponseRuleAction.Protect => "protect",
                GetEffectiveProtectedFieldPolicyResponseRuleAction.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetEffectiveProtectedFieldPolicyResponseRuleAction? ToEnum(string value)
        {
            return value switch
            {
                "hide" => GetEffectiveProtectedFieldPolicyResponseRuleAction.Hide,
                "protect" => GetEffectiveProtectedFieldPolicyResponseRuleAction.Protect,
                "redact" => GetEffectiveProtectedFieldPolicyResponseRuleAction.Redact,
                _ => null,
            };
        }
    }
}