
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The category of the secret: env_var for regular environment variables, ai_provider for AI provider API keys, sandbox_provider for sandbox provider credentials, automation_integration for automation delivery credentials<br/>
    /// Default Value: env_var
    /// </summary>
    public enum PostEnvVarRequestSecretCategory
    {
        /// <summary>
        /// env_var for regular environment variables, ai_provider for AI provider API keys, sandbox_provider for sandbox provider credentials, automation_integration for automation delivery credentials
        /// </summary>
        AiProvider,
        /// <summary>
        /// env_var for regular environment variables, ai_provider for AI provider API keys, sandbox_provider for sandbox provider credentials, automation_integration for automation delivery credentials
        /// </summary>
        AutomationIntegration,
        /// <summary>
        /// env_var for regular environment variables, ai_provider for AI provider API keys, sandbox_provider for sandbox provider credentials, automation_integration for automation delivery credentials
        /// </summary>
        EnvVar,
        /// <summary>
        /// env_var for regular environment variables, ai_provider for AI provider API keys, sandbox_provider for sandbox provider credentials, automation_integration for automation delivery credentials
        /// </summary>
        SandboxProvider,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PostEnvVarRequestSecretCategoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PostEnvVarRequestSecretCategory value)
        {
            return value switch
            {
                PostEnvVarRequestSecretCategory.AiProvider => "ai_provider",
                PostEnvVarRequestSecretCategory.AutomationIntegration => "automation_integration",
                PostEnvVarRequestSecretCategory.EnvVar => "env_var",
                PostEnvVarRequestSecretCategory.SandboxProvider => "sandbox_provider",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PostEnvVarRequestSecretCategory? ToEnum(string value)
        {
            return value switch
            {
                "ai_provider" => PostEnvVarRequestSecretCategory.AiProvider,
                "automation_integration" => PostEnvVarRequestSecretCategory.AutomationIntegration,
                "env_var" => PostEnvVarRequestSecretCategory.EnvVar,
                "sandbox_provider" => PostEnvVarRequestSecretCategory.SandboxProvider,
                _ => null,
            };
        }
    }
}