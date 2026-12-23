
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The object type that the ACL applies to
    /// </summary>
    public enum PatchProtectedFieldRuleResponseScopeObjectType
    {
        /// <summary>
        ///
        /// </summary>
        Organization,
        /// <summary>
        ///
        /// </summary>
        Project,
        /// <summary>
        ///
        /// </summary>
        ProjectGroupProjects,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleResponseScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleResponseScopeObjectType value)
        {
            return value switch
            {
                PatchProtectedFieldRuleResponseScopeObjectType.Organization => "organization",
                PatchProtectedFieldRuleResponseScopeObjectType.Project => "project",
                PatchProtectedFieldRuleResponseScopeObjectType.ProjectGroupProjects => "project_group_projects",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleResponseScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => PatchProtectedFieldRuleResponseScopeObjectType.Organization,
                "project" => PatchProtectedFieldRuleResponseScopeObjectType.Project,
                "project_group_projects" => PatchProtectedFieldRuleResponseScopeObjectType.ProjectGroupProjects,
                _ => null,
            };
        }
    }
}