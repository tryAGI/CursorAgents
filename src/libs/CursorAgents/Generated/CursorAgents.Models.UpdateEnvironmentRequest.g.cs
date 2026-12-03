
#nullable enable

namespace CursorAgents
{
    /// <summary>
    /// Send `name`, `environmentJson`, `repos`, `repoFile`, or any combination. `repos` requires `environmentJson`, and `repoFile` requires both `repos` and `environmentJson`. A request applies every field it sends together, so either all of them change or none do. Send `buildSettings` on its own; a request that also sends `name`, `environmentJson`, `repos`, or `repoFile` returns `400 validation_error`.
    /// </summary>
    public sealed partial class UpdateEnvironmentRequest
    {
        /// <summary>
        /// New display name. It must differ from the names of the owner's other environments; a name the owner already uses returns `409 environment_name_conflict`.<br/>
        /// Example: Web app (staging)
        /// </summary>
        /// <example>Web app (staging)</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Replacement `environment.json`, as a JSON-encoded string, using the same schema as a `.cursor/environment.json` file. It replaces the whole configuration. An invalid configuration returns `400 validation_error`. An environment locked to its configuration file (see `EnvironmentRepoFile`) returns `409 repo_file_environment_locked`.<br/>
        /// Example: {"install": "pnpm install --frozen-lockfile", "start": "sudo service docker start"}
        /// </summary>
        /// <example>{"install": "pnpm install --frozen-lockfile", "start": "sudo service docker start"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("environmentJson")]
        public string? EnvironmentJson { get; set; }

        /// <summary>
        /// The environment's full list of repositories, replacing the<br/>
        /// current list. It follows the same rules as `repos` on<br/>
        /// POST /v1/environments. Send `environmentJson` with it, because a<br/>
        /// repository change saves the whole configuration; `repos` without<br/>
        /// `environmentJson` returns `400 validation_error`. To keep the<br/>
        /// current configuration, send the `environmentJson` from<br/>
        /// GET /v1/environments/{id}, or `"{}"` when it returns none.<br/>
        /// Only environments with two or more repositories can change them,<br/>
        /// and they must keep at least two. Sending the current list<br/>
        /// unchanged doesn't count as a change. Otherwise an environment<br/>
        /// without repositories, a single-repository environment, or a list<br/>
        /// with fewer than two returns `409 environment_repo_edit_blocked`.<br/>
        /// When the environment reads its configuration from a repository<br/>
        /// file (`repoFile` on GET /v1/environments/{id}) and the request<br/>
        /// doesn't send `repoFile`, the file stays the configuration source.<br/>
        /// The list must then keep the `repoFile.url` repository, or the<br/>
        /// request returns `409 repo_file_repo_removed`. Repositories are<br/>
        /// compared as for `repoFile.url` on POST /v1/environments. When the<br/>
        /// list names that repository in several forms, the first entry is<br/>
        /// kept and the others dropped. For Bitbucket Server, send the URL<br/>
        /// GET returns. An environment locked to its configuration file (see<br/>
        /// `EnvironmentRepoFile`) returns `409 repo_file_environment_locked`<br/>
        /// for any `repos`. Stored repositories Cursor can't read return<br/>
        /// `400 stored_repos_unreadable`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repos")]
        public global::System.Collections.Generic.IList<global::CursorAgents.EnvironmentRepo>? Repos { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("repoFile")]
        public global::CursorAgents.UpdateEnvironmentRepoFile? RepoFile { get; set; }

        /// <summary>
        /// New values for any of the build settings GET /v1/environments/{id} returns. Fields you leave out stay unchanged, and `null` resets a field to its default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildSettings")]
        public global::CursorAgents.UpdateEnvironmentBuildSettings? BuildSettings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEnvironmentRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// New display name. It must differ from the names of the owner's other environments; a name the owner already uses returns `409 environment_name_conflict`.<br/>
        /// Example: Web app (staging)
        /// </param>
        /// <param name="environmentJson">
        /// Replacement `environment.json`, as a JSON-encoded string, using the same schema as a `.cursor/environment.json` file. It replaces the whole configuration. An invalid configuration returns `400 validation_error`. An environment locked to its configuration file (see `EnvironmentRepoFile`) returns `409 repo_file_environment_locked`.<br/>
        /// Example: {"install": "pnpm install --frozen-lockfile", "start": "sudo service docker start"}
        /// </param>
        /// <param name="repos">
        /// The environment's full list of repositories, replacing the<br/>
        /// current list. It follows the same rules as `repos` on<br/>
        /// POST /v1/environments. Send `environmentJson` with it, because a<br/>
        /// repository change saves the whole configuration; `repos` without<br/>
        /// `environmentJson` returns `400 validation_error`. To keep the<br/>
        /// current configuration, send the `environmentJson` from<br/>
        /// GET /v1/environments/{id}, or `"{}"` when it returns none.<br/>
        /// Only environments with two or more repositories can change them,<br/>
        /// and they must keep at least two. Sending the current list<br/>
        /// unchanged doesn't count as a change. Otherwise an environment<br/>
        /// without repositories, a single-repository environment, or a list<br/>
        /// with fewer than two returns `409 environment_repo_edit_blocked`.<br/>
        /// When the environment reads its configuration from a repository<br/>
        /// file (`repoFile` on GET /v1/environments/{id}) and the request<br/>
        /// doesn't send `repoFile`, the file stays the configuration source.<br/>
        /// The list must then keep the `repoFile.url` repository, or the<br/>
        /// request returns `409 repo_file_repo_removed`. Repositories are<br/>
        /// compared as for `repoFile.url` on POST /v1/environments. When the<br/>
        /// list names that repository in several forms, the first entry is<br/>
        /// kept and the others dropped. For Bitbucket Server, send the URL<br/>
        /// GET returns. An environment locked to its configuration file (see<br/>
        /// `EnvironmentRepoFile`) returns `409 repo_file_environment_locked`<br/>
        /// for any `repos`. Stored repositories Cursor can't read return<br/>
        /// `400 stored_repos_unreadable`.
        /// </param>
        /// <param name="repoFile">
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
        /// </param>
        /// <param name="buildSettings">
        /// New values for any of the build settings GET /v1/environments/{id} returns. Fields you leave out stay unchanged, and `null` resets a field to its default.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateEnvironmentRequest(
            string? name,
            string? environmentJson,
            global::System.Collections.Generic.IList<global::CursorAgents.EnvironmentRepo>? repos,
            global::CursorAgents.UpdateEnvironmentRepoFile? repoFile,
            global::CursorAgents.UpdateEnvironmentBuildSettings? buildSettings)
        {
            this.Name = name;
            this.EnvironmentJson = environmentJson;
            this.Repos = repos;
            this.RepoFile = repoFile;
            this.BuildSettings = buildSettings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEnvironmentRequest" /> class.
        /// </summary>
        public UpdateEnvironmentRequest()
        {
        }

    }
}