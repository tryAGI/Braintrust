
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PutProtectedFieldPolicyResponseRuleVariant2Action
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
    public static class PutProtectedFieldPolicyResponseRuleVariant2ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyResponseRuleVariant2Action value)
        {
            return value switch
            {
                PutProtectedFieldPolicyResponseRuleVariant2Action.Hide => "hide",
                PutProtectedFieldPolicyResponseRuleVariant2Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyResponseRuleVariant2Action? ToEnum(string value)
        {
            return value switch
            {
                "hide" => PutProtectedFieldPolicyResponseRuleVariant2Action.Hide,
                "redact" => PutProtectedFieldPolicyResponseRuleVariant2Action.Redact,
                _ => null,
            };
        }
    }
}