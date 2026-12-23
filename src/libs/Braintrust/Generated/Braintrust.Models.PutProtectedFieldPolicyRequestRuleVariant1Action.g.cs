
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PutProtectedFieldPolicyRequestRuleVariant1Action
    {
        /// <summary>
        ///
        /// </summary>
        Redact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutProtectedFieldPolicyRequestRuleVariant1ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyRequestRuleVariant1Action value)
        {
            return value switch
            {
                PutProtectedFieldPolicyRequestRuleVariant1Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyRequestRuleVariant1Action? ToEnum(string value)
        {
            return value switch
            {
                "redact" => PutProtectedFieldPolicyRequestRuleVariant1Action.Redact,
                _ => null,
            };
        }
    }
}