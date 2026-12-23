
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Policy stage to inspect: 'ingest' or 'read'.
    /// </summary>
    public enum GetEffectiveProtectedFieldPolicyStage
    {
        /// <summary>
        /// 'ingest' or 'read'.
        /// </summary>
        Ingest,
        /// <summary>
        /// 'ingest' or 'read'.
        /// </summary>
        Read,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetEffectiveProtectedFieldPolicyStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetEffectiveProtectedFieldPolicyStage value)
        {
            return value switch
            {
                GetEffectiveProtectedFieldPolicyStage.Ingest => "ingest",
                GetEffectiveProtectedFieldPolicyStage.Read => "read",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetEffectiveProtectedFieldPolicyStage? ToEnum(string value)
        {
            return value switch
            {
                "ingest" => GetEffectiveProtectedFieldPolicyStage.Ingest,
                "read" => GetEffectiveProtectedFieldPolicyStage.Read,
                _ => null,
            };
        }
    }
}