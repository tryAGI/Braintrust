
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The object type that the ACL applies to
    /// </summary>
    public enum CreateProtectedFieldRuleResponseScopeObjectType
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
    public static class CreateProtectedFieldRuleResponseScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProtectedFieldRuleResponseScopeObjectType value)
        {
            return value switch
            {
                CreateProtectedFieldRuleResponseScopeObjectType.Organization => "organization",
                CreateProtectedFieldRuleResponseScopeObjectType.Project => "project",
                CreateProtectedFieldRuleResponseScopeObjectType.ProjectGroupProjects => "project_group_projects",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProtectedFieldRuleResponseScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => CreateProtectedFieldRuleResponseScopeObjectType.Organization,
                "project" => CreateProtectedFieldRuleResponseScopeObjectType.Project,
                "project_group_projects" => CreateProtectedFieldRuleResponseScopeObjectType.ProjectGroupProjects,
                _ => null,
            };
        }
    }
}