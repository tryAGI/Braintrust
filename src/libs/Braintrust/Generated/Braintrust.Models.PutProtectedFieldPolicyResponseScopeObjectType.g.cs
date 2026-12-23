
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The object type that the ACL applies to
    /// </summary>
    public enum PutProtectedFieldPolicyResponseScopeObjectType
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
    public static class PutProtectedFieldPolicyResponseScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyResponseScopeObjectType value)
        {
            return value switch
            {
                PutProtectedFieldPolicyResponseScopeObjectType.Organization => "organization",
                PutProtectedFieldPolicyResponseScopeObjectType.Project => "project",
                PutProtectedFieldPolicyResponseScopeObjectType.ProjectGroupProjects => "project_group_projects",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyResponseScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => PutProtectedFieldPolicyResponseScopeObjectType.Organization,
                "project" => PutProtectedFieldPolicyResponseScopeObjectType.Project,
                "project_group_projects" => PutProtectedFieldPolicyResponseScopeObjectType.ProjectGroupProjects,
                _ => null,
            };
        }
    }
}