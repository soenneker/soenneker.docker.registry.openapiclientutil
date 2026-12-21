using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Docker.Registry.HttpClients.Abstract;
using Soenneker.Docker.Registry.OpenApiClientUtil.Abstract;
using Soenneker.Docker.Registry.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Docker.Registry.OpenApiClientUtil;

/// <inheritdoc cref="IDockerRegistryOpenApiClientUtil" />
public sealed class DockerRegistryOpenApiClientUtil : IDockerRegistryOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<DockerRegistryOpenApiClient> _client;

    public DockerRegistryOpenApiClientUtil(IDockerRegistryOpenApiHttpClient httpClientUtil, IConfiguration configuration)
    {
        _client = new AsyncSingleton<DockerRegistryOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (IDockerRegistryOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new DockerRegistryOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<DockerRegistryOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
