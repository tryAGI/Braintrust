
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The category of the secret<br/>
    /// Default Value: env_var
    /// </summary>
    public enum PutEnvVarRequestSecretCategory
    {
        /// <summary>
        ///
        /// </summary>
        AiProvider,
        /// <summary>
        ///
        /// </summary>
        AutomationIntegration,
        /// <summary>
        ///
        /// </summary>
        EnvVar,
        /// <summary>
        ///
        /// </summary>
        SandboxProvider,
        /// <summary>
        ///
        /// </summary>
        WorldService,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutEnvVarRequestSecretCategoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutEnvVarRequestSecretCategory value)
        {
            return value switch
            {
                PutEnvVarRequestSecretCategory.AiProvider => "ai_provider",
                PutEnvVarRequestSecretCategory.AutomationIntegration => "automation_integration",
                PutEnvVarRequestSecretCategory.EnvVar => "env_var",
                PutEnvVarRequestSecretCategory.SandboxProvider => "sandbox_provider",
                PutEnvVarRequestSecretCategory.WorldService => "world_service",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutEnvVarRequestSecretCategory? ToEnum(string value)
        {
            return value switch
            {
                "ai_provider" => PutEnvVarRequestSecretCategory.AiProvider,
                "automation_integration" => PutEnvVarRequestSecretCategory.AutomationIntegration,
                "env_var" => PutEnvVarRequestSecretCategory.EnvVar,
                "sandbox_provider" => PutEnvVarRequestSecretCategory.SandboxProvider,
                "world_service" => PutEnvVarRequestSecretCategory.WorldService,
                _ => null,
            };
        }
    }
}