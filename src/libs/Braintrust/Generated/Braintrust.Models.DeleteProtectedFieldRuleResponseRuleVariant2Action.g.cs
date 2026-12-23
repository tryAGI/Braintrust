
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum DeleteProtectedFieldRuleResponseRuleVariant2Action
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
    public static class DeleteProtectedFieldRuleResponseRuleVariant2ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteProtectedFieldRuleResponseRuleVariant2Action value)
        {
            return value switch
            {
                DeleteProtectedFieldRuleResponseRuleVariant2Action.Hide => "hide",
                DeleteProtectedFieldRuleResponseRuleVariant2Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteProtectedFieldRuleResponseRuleVariant2Action? ToEnum(string value)
        {
            return value switch
            {
                "hide" => DeleteProtectedFieldRuleResponseRuleVariant2Action.Hide,
                "redact" => DeleteProtectedFieldRuleResponseRuleVariant2Action.Redact,
                _ => null,
            };
        }
    }
}