
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateProtectedFieldRuleRequestRuleVariant2Action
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
    public static class CreateProtectedFieldRuleRequestRuleVariant2ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProtectedFieldRuleRequestRuleVariant2Action value)
        {
            return value switch
            {
                CreateProtectedFieldRuleRequestRuleVariant2Action.Hide => "hide",
                CreateProtectedFieldRuleRequestRuleVariant2Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProtectedFieldRuleRequestRuleVariant2Action? ToEnum(string value)
        {
            return value switch
            {
                "hide" => CreateProtectedFieldRuleRequestRuleVariant2Action.Hide,
                "redact" => CreateProtectedFieldRuleRequestRuleVariant2Action.Redact,
                _ => null,
            };
        }
    }
}