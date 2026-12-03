#nullable enable

namespace CursorAgents
{
    public partial interface ICursorAgentsClient
    {
        /// <summary>
        /// Update an environment<br/>
        /// Rename an environment, replace its configuration, replace its repositories, set or clear the configuration file it reads, or any combination. A request applies every field it sends together, so either all of them change or none do. Change build settings with `buildSettings` in a request of its own. An environment that doesn't exist or isn't visible to the API key returns `404 environment_not_found`.
        /// </summary>
        /// <param name="id">
        /// Example: 8f14e45f-ceea-4e6b-9c3a-1d2e3f4a5b6c
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CursorAgents.ApiException"></exception>
        global::System.Threading.Tasks.Task UpdateEnvironmentAsync(
            global::System.Guid id,

            global::CursorAgents.UpdateEnvironmentRequest request,
            global::CursorAgents.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an environment<br/>
        /// Rename an environment, replace its configuration, replace its repositories, set or clear the configuration file it reads, or any combination. A request applies every field it sends together, so either all of them change or none do. Change build settings with `buildSettings` in a request of its own. An environment that doesn't exist or isn't visible to the API key returns `404 environment_not_found`.
        /// </summary>
        /// <param name="id">
        /// Example: 8f14e45f-ceea-4e6b-9c3a-1d2e3f4a5b6c
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CursorAgents.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CursorAgents.AutoSDKHttpResponse> UpdateEnvironmentAsResponseAsync(
            global::System.Guid id,

            global::CursorAgents.UpdateEnvironmentRequest request,
            global::CursorAgents.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an environment<br/>
        /// Rename an environment, replace its configuration, replace its repositories, set or clear the configuration file it reads, or any combination. A request applies every field it sends together, so either all of them change or none do. Change build settings with `buildSettings` in a request of its own. An environment that doesn't exist or isn't visible to the API key returns `404 environment_not_found`.
        /// </summary>
        /// <param name="id">
        /// Example: 8f14e45f-ceea-4e6b-9c3a-1d2e3f4a5b6c
        /// </param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task UpdateEnvironmentAsync(
            global::System.Guid id,
            string? name = default,
            string? environmentJson = default,
            global::System.Collections.Generic.IList<global::CursorAgents.EnvironmentRepo>? repos = default,
            global::CursorAgents.UpdateEnvironmentRepoFile? repoFile = default,
            global::CursorAgents.UpdateEnvironmentBuildSettings? buildSettings = default,
            global::CursorAgents.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}