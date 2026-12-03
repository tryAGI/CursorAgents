
#nullable enable

namespace CursorAgents
{
    /// <summary>
    /// A configuration file in one of `repos` for the environment to<br/>
    /// read, with the same fields and rules as `repoFile` on<br/>
    /// POST /v1/environments, or `null` to stop reading a file. An object<br/>
    /// replaces any file the environment read before. Leave `repoFile`<br/>
    /// out to keep the current file. Send `repos` and `environmentJson`<br/>
    /// with it, because a change to the configuration file saves the<br/>
    /// whole configuration; `repoFile` without both returns<br/>
    /// `400 validation_error`. To keep the current repositories and<br/>
    /// configuration while setting or changing the file, send them from<br/>
    /// GET /v1/environments/{id}, with `"{}"` when it returns no<br/>
    /// `environmentJson`. With `null`, the environment uses the<br/>
    /// `environmentJson` you send from then on, so send the file's<br/>
    /// contents to keep what it configured.<br/>
    /// `repos` follows its usual rules, so send the current list to<br/>
    /// change only the file. A `url` that isn't one of `repos` returns<br/>
    /// `400 validation_error`. Changing the file can change the primary<br/>
    /// repository, and setting a file on a single-repository environment<br/>
    /// locks it to that file (see `EnvironmentRepoFile`). A locked<br/>
    /// environment returns `409 repo_file_environment_locked` for any<br/>
    /// `repoFile`, including `null`.
    /// </summary>
    public sealed partial class UpdateEnvironmentRepoFile
    {
        /// <summary>
        /// URL of the repository that holds the configuration file. It must name one of `repos`, matched as for POST /v1/environments.<br/>
        /// Example: https://github.com/your-org/your-repo
        /// </summary>
        /// <example>https://github.com/your-org/your-repo</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Path of the configuration file in the repository.<br/>
        /// Default Value: .cursor/environment.json<br/>
        /// Example: .cursor/environment.json
        /// </summary>
        /// <example>.cursor/environment.json</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEnvironmentRepoFile" /> class.
        /// </summary>
        /// <param name="url">
        /// URL of the repository that holds the configuration file. It must name one of `repos`, matched as for POST /v1/environments.<br/>
        /// Example: https://github.com/your-org/your-repo
        /// </param>
        /// <param name="path">
        /// Path of the configuration file in the repository.<br/>
        /// Default Value: .cursor/environment.json<br/>
        /// Example: .cursor/environment.json
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateEnvironmentRepoFile(
            string url,
            string? path)
        {
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Path = path;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEnvironmentRepoFile" /> class.
        /// </summary>
        public UpdateEnvironmentRepoFile()
        {
        }

    }
}