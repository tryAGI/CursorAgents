
#nullable enable

namespace CursorAgents
{
    /// <summary>
    /// A configuration file in one of the environment's repositories for the environment to read.
    /// </summary>
    public sealed partial class CreateEnvironmentRepoFile
    {
        /// <summary>
        /// URL of the repository that holds the configuration file. It must name one of `repos`, or the request returns `400 validation_error`. Repositories are compared by identity, so a trailing `.git` or slash, a missing scheme, a leading `www.`, or different letter case still match. For Bitbucket Server, send the repository's browse URL in both `repos` and `url`, not its clone URL.<br/>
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
        /// Initializes a new instance of the <see cref="CreateEnvironmentRepoFile" /> class.
        /// </summary>
        /// <param name="url">
        /// URL of the repository that holds the configuration file. It must name one of `repos`, or the request returns `400 validation_error`. Repositories are compared by identity, so a trailing `.git` or slash, a missing scheme, a leading `www.`, or different letter case still match. For Bitbucket Server, send the repository's browse URL in both `repos` and `url`, not its clone URL.<br/>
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
        public CreateEnvironmentRepoFile(
            string url,
            string? path)
        {
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Path = path;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateEnvironmentRepoFile" /> class.
        /// </summary>
        public CreateEnvironmentRepoFile()
        {
        }

    }
}