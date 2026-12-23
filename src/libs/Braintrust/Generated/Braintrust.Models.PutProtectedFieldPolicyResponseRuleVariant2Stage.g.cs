
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PutProtectedFieldPolicyResponseRuleVariant2Stage
    {
        /// <summary>
        ///
        /// </summary>
        Read,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutProtectedFieldPolicyResponseRuleVariant2StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyResponseRuleVariant2Stage value)
        {
            return value switch
            {
                PutProtectedFieldPolicyResponseRuleVariant2Stage.Read => "read",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyResponseRuleVariant2Stage? ToEnum(string value)
        {
            return value switch
            {
                "read" => PutProtectedFieldPolicyResponseRuleVariant2Stage.Read,
                _ => null,
            };
        }
    }
}