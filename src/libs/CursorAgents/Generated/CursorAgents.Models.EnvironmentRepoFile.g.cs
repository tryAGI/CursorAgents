
#nullable enable

namespace CursorAgents
{
    /// <summary>
    /// The file in a repository that an environment reads its<br/>
    /// configuration from. Omitted when the environment doesn't read a<br/>
    /// file. Agents and Builds read the file when they start. Cursor<br/>
    /// doesn't check that the file exists. When the file is missing,<br/>
    /// empty, or unreadable, Builds fail and agents fall back to the<br/>
    /// environment's saved configuration, or an empty one. A file that<br/>
    /// isn't a valid configuration fails both.<br/>
    /// In an environment with two or more repositories, the file's<br/>
    /// repository is the primary repository. Without a file, the first<br/>
    /// entry in `repos` is. An environment whose only repository holds<br/>
    /// its configuration file is locked to that file, including one<br/>
    /// created with `repoFile`: PATCH /v1/environments/{id} returns<br/>
    /// `409 repo_file_environment_locked` for any otherwise valid request<br/>
    /// that sends `environmentJson`, `repos`, or `repoFile`. To change its<br/>
    /// configuration, edit the file, or create a new environment.
    /// </summary>
    public sealed partial class EnvironmentRepoFile
    {
        /// <summary>
        /// URL of the repository that holds the configuration file.<br/>
        /// Example: https://github.com/your-org/your-repo
        /// </summary>
        /// <example>https://github.com/your-org/your-repo</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Path of the configuration file in the repository.<br/>
        /// Example: .cursor/environment.json
        /// </summary>
        /// <example>.cursor/environment.json</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EnvironmentRepoFile" /> class.
        /// </summary>
        /// <param name="url">
        /// URL of the repository that holds the configuration file.<br/>
        /// Example: https://github.com/your-org/your-repo
        /// </param>
        /// <param name="path">
        /// Path of the configuration file in the repository.<br/>
        /// Example: .cursor/environment.json
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EnvironmentRepoFile(
            string url,
            string path)
        {
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EnvironmentRepoFile" /> class.
        /// </summary>
        public EnvironmentRepoFile()
        {
        }

    }
}