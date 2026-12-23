
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PutProtectedFieldPolicyResponseRuleVariant1Stage
    {
        /// <summary>
        ///
        /// </summary>
        Ingest,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutProtectedFieldPolicyResponseRuleVariant1StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyResponseRuleVariant1Stage value)
        {
            return value switch
            {
                PutProtectedFieldPolicyResponseRuleVariant1Stage.Ingest => "ingest",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyResponseRuleVariant1Stage? ToEnum(string value)
        {
            return value switch
            {
                "ingest" => PutProtectedFieldPolicyResponseRuleVariant1Stage.Ingest,
                _ => null,
            };
        }
    }
}