
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum GetProtectedFieldPolicyResponseRuleVariant1Stage
    {
        /// <summary>
        ///
        /// </summary>
        Ingest,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetProtectedFieldPolicyResponseRuleVariant1StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProtectedFieldPolicyResponseRuleVariant1Stage value)
        {
            return value switch
            {
                GetProtectedFieldPolicyResponseRuleVariant1Stage.Ingest => "ingest",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProtectedFieldPolicyResponseRuleVariant1Stage? ToEnum(string value)
        {
            return value switch
            {
                "ingest" => GetProtectedFieldPolicyResponseRuleVariant1Stage.Ingest,
                _ => null,
            };
        }
    }
}