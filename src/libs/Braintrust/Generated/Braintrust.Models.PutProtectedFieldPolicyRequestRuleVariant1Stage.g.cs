
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PutProtectedFieldPolicyRequestRuleVariant1Stage
    {
        /// <summary>
        ///
        /// </summary>
        Ingest,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutProtectedFieldPolicyRequestRuleVariant1StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyRequestRuleVariant1Stage value)
        {
            return value switch
            {
                PutProtectedFieldPolicyRequestRuleVariant1Stage.Ingest => "ingest",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyRequestRuleVariant1Stage? ToEnum(string value)
        {
            return value switch
            {
                "ingest" => PutProtectedFieldPolicyRequestRuleVariant1Stage.Ingest,
                _ => null,
            };
        }
    }
}