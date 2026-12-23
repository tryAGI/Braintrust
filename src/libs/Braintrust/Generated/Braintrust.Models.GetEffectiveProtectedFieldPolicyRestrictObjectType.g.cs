
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Object type the policy applies to: 'project_log' (default; supports ingest and read rules) or 'dataset' (read rules only).<br/>
    /// Default Value: project_log
    /// </summary>
    public enum GetEffectiveProtectedFieldPolicyRestrictObjectType
    {
        /// <summary>
        /// 'project_log' (default; supports ingest and read rules) or 'dataset' (read rules only).
        /// </summary>
        Dataset,
        /// <summary>
        /// 'project_log' (default; supports ingest and read rules) or 'dataset' (read rules only).
        /// </summary>
        ProjectLog,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetEffectiveProtectedFieldPolicyRestrictObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetEffectiveProtectedFieldPolicyRestrictObjectType value)
        {
            return value switch
            {
                GetEffectiveProtectedFieldPolicyRestrictObjectType.Dataset => "dataset",
                GetEffectiveProtectedFieldPolicyRestrictObjectType.ProjectLog => "project_log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetEffectiveProtectedFieldPolicyRestrictObjectType? ToEnum(string value)
        {
            return value switch
            {
                "dataset" => GetEffectiveProtectedFieldPolicyRestrictObjectType.Dataset,
                "project_log" => GetEffectiveProtectedFieldPolicyRestrictObjectType.ProjectLog,
                _ => null,
            };
        }
    }
}