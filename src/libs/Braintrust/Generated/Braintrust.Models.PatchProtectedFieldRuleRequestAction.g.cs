
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Action to take: 'redact' (ingest and read) or 'hide' (read only).
    /// </summary>
    public enum PatchProtectedFieldRuleRequestAction
    {
        /// <summary>
        /// 'redact' (ingest and read) or 'hide' (read only).
        /// </summary>
        Hide,
        /// <summary>
        /// 'redact' (ingest and read) or 'hide' (read only).
        /// </summary>
        Redact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleRequestActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleRequestAction value)
        {
            return value switch
            {
                PatchProtectedFieldRuleRequestAction.Hide => "hide",
                PatchProtectedFieldRuleRequestAction.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleRequestAction? ToEnum(string value)
        {
            return value switch
            {
                "hide" => PatchProtectedFieldRuleRequestAction.Hide,
                "redact" => PatchProtectedFieldRuleRequestAction.Redact,
                _ => null,
            };
        }
    }
}