
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The request to invoke a function
    /// </summary>
    public sealed partial class InvokeApi
    {
        /// <summary>
        /// A label identifying the caller, used to attribute usage
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_source")]
        public string? RequestSource { get; set; }

        /// <summary>
        /// Argument to the function, which can be any JSON serializable value
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        public object? Input { get; set; }

        /// <summary>
        /// Whether classifier input is a scorer row with input, output, expected, and metadata fields, rather than an arbitrary JSON value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_is_row")]
        public bool? InputIsRow { get; set; }

        /// <summary>
        /// The expected output of the function
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected")]
        public object? Expected { get; set; }

        /// <summary>
        /// Any relevant metadata to log on the span. For prompts, this is available as the `metadata` template variable. For code functions, this is passed through hooks and is not added to `input`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Any relevant tags to log on the span.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<string>? Tags { get; set; }

        /// <summary>
        /// If the function is an LLM, additional messages to pass along to it
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messages")]
        public global::System.Collections.Generic.IList<global::Braintrust.ChatCompletionMessageParam>? Messages { get; set; }

        /// <summary>
        /// Options for tracing the function call
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.InvokeParentJsonConverter))]
        public global::Braintrust.InvokeParent? Parent { get; set; }

        /// <summary>
        /// Whether to stream the response. If true, results will be returned in the Braintrust SSE format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

        /// <summary>
        /// The mode format of the returned value (defaults to 'auto')
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.StreamingModeJsonConverter))]
        public global::Braintrust.StreamingMode? Mode { get; set; }

        /// <summary>
        /// If true, throw an error if one of the variables in the prompt is not present in the input
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("strict")]
        public bool? Strict { get; set; }

        /// <summary>
        /// Map of MCP server URL to auth credentials
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_auth")]
        public global::System.Collections.Generic.Dictionary<string, global::Braintrust.InvokeApiMcpAuth2>? McpAuth { get; set; }

        /// <summary>
        /// Partial function definition to merge with the function being invoked. Fields are validated against the function type's schema at runtime. For facets: { preprocessor?, prompt?, model? }. For prompts: { model?, ... }.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overrides")]
        public object? Overrides { get; set; }

        /// <summary>
        /// Name of the AI provider secret to pin this invocation to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint_name")]
        public string? EndpointName { get; set; }

        /// <summary>
        /// The version of the function
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InvokeApi" /> class.
        /// </summary>
        /// <param name="requestSource">
        /// A label identifying the caller, used to attribute usage
        /// </param>
        /// <param name="input">
        /// Argument to the function, which can be any JSON serializable value
        /// </param>
        /// <param name="inputIsRow">
        /// Whether classifier input is a scorer row with input, output, expected, and metadata fields, rather than an arbitrary JSON value.
        /// </param>
        /// <param name="expected">
        /// The expected output of the function
        /// </param>
        /// <param name="metadata">
        /// Any relevant metadata to log on the span. For prompts, this is available as the `metadata` template variable. For code functions, this is passed through hooks and is not added to `input`.
        /// </param>
        /// <param name="tags">
        /// Any relevant tags to log on the span.
        /// </param>
        /// <param name="messages">
        /// If the function is an LLM, additional messages to pass along to it
        /// </param>
        /// <param name="parent">
        /// Options for tracing the function call
        /// </param>
        /// <param name="stream">
        /// Whether to stream the response. If true, results will be returned in the Braintrust SSE format.
        /// </param>
        /// <param name="mode">
        /// The mode format of the returned value (defaults to 'auto')
        /// </param>
        /// <param name="strict">
        /// If true, throw an error if one of the variables in the prompt is not present in the input
        /// </param>
        /// <param name="mcpAuth">
        /// Map of MCP server URL to auth credentials
        /// </param>
        /// <param name="overrides">
        /// Partial function definition to merge with the function being invoked. Fields are validated against the function type's schema at runtime. For facets: { preprocessor?, prompt?, model? }. For prompts: { model?, ... }.
        /// </param>
        /// <param name="endpointName">
        /// Name of the AI provider secret to pin this invocation to.
        /// </param>
        /// <param name="version">
        /// The version of the function
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InvokeApi(
            string? requestSource,
            object? input,
            bool? inputIsRow,
            object? expected,
            object? metadata,
            global::System.Collections.Generic.IList<string>? tags,
            global::System.Collections.Generic.IList<global::Braintrust.ChatCompletionMessageParam>? messages,
            global::Braintrust.InvokeParent? parent,
            bool? stream,
            global::Braintrust.StreamingMode? mode,
            bool? strict,
            global::System.Collections.Generic.Dictionary<string, global::Braintrust.InvokeApiMcpAuth2>? mcpAuth,
            object? overrides,
            string? endpointName,
            string? version)
        {
            this.RequestSource = requestSource;
            this.Input = input;
            this.InputIsRow = inputIsRow;
            this.Expected = expected;
            this.Metadata = metadata;
            this.Tags = tags;
            this.Messages = messages;
            this.Parent = parent;
            this.Stream = stream;
            this.Mode = mode;
            this.Strict = strict;
            this.McpAuth = mcpAuth;
            this.Overrides = overrides;
            this.EndpointName = endpointName;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvokeApi" /> class.
        /// </summary>
        public InvokeApi()
        {
        }

    }
}