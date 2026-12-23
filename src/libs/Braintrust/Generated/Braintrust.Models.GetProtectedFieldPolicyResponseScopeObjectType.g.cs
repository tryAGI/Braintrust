
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The object type that the ACL applies to
    /// </summary>
    public enum GetProtectedFieldPolicyResponseScopeObjectType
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
    public static class GetProtectedFieldPolicyResponseScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProtectedFieldPolicyResponseScopeObjectType value)
        {
            return value switch
            {
                GetProtectedFieldPolicyResponseScopeObjectType.Organization => "organization",
                GetProtectedFieldPolicyResponseScopeObjectType.Project => "project",
                GetProtectedFieldPolicyResponseScopeObjectType.ProjectGroupProjects => "project_group_projects",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProtectedFieldPolicyResponseScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => GetProtectedFieldPolicyResponseScopeObjectType.Organization,
                "project" => GetProtectedFieldPolicyResponseScopeObjectType.Project,
                "project_group_projects" => GetProtectedFieldPolicyResponseScopeObjectType.ProjectGroupProjects,
                _ => null,
            };
        }
    }
}