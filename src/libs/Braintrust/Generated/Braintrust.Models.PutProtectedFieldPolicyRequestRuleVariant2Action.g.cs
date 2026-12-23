
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PutProtectedFieldPolicyRequestRuleVariant2Action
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
    public static class PutProtectedFieldPolicyRequestRuleVariant2ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyRequestRuleVariant2Action value)
        {
            return value switch
            {
                PutProtectedFieldPolicyRequestRuleVariant2Action.Hide => "hide",
                PutProtectedFieldPolicyRequestRuleVariant2Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyRequestRuleVariant2Action? ToEnum(string value)
        {
            return value switch
            {
                "hide" => PutProtectedFieldPolicyRequestRuleVariant2Action.Hide,
                "redact" => PutProtectedFieldPolicyRequestRuleVariant2Action.Redact,
                _ => null,
            };
        }
    }
}