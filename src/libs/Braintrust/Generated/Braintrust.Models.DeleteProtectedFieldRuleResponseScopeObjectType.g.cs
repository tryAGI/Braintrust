
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The object type that the ACL applies to
    /// </summary>
    public enum DeleteProtectedFieldRuleResponseScopeObjectType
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
    public static class DeleteProtectedFieldRuleResponseScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteProtectedFieldRuleResponseScopeObjectType value)
        {
            return value switch
            {
                DeleteProtectedFieldRuleResponseScopeObjectType.Organization => "organization",
                DeleteProtectedFieldRuleResponseScopeObjectType.Project => "project",
                DeleteProtectedFieldRuleResponseScopeObjectType.ProjectGroupProjects => "project_group_projects",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteProtectedFieldRuleResponseScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => DeleteProtectedFieldRuleResponseScopeObjectType.Organization,
                "project" => DeleteProtectedFieldRuleResponseScopeObjectType.Project,
                "project_group_projects" => DeleteProtectedFieldRuleResponseScopeObjectType.ProjectGroupProjects,
                _ => null,
            };
        }
    }
}