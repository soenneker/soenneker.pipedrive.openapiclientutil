using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Dictionaries.Singletons;
using Soenneker.Extensions.Configuration;
using Soenneker.Extensions.ValueTask;
using Soenneker.Pipedrive.HttpClients.Abstract;
using Soenneker.Pipedrive.OpenApiClientUtil.Abstract;
using Soenneker.Pipedrive.OpenApiClient;

namespace Soenneker.Pipedrive.OpenApiClientUtil;

/// <inheritdoc cref="IPipedriveOpenApiClientUtil" />
public sealed class PipedriveOpenApiClientUtil : IPipedriveOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly SingletonDictionary<PipedriveOpenApiClient> _clients;
    private readonly IConfiguration _configuration;

    public PipedriveOpenApiClientUtil(IPipedriveOpenApiHttpClient httpClientUtil, IConfiguration configuration)
    {
        _configuration = configuration;
        _clients = new SingletonDictionary<PipedriveOpenApiClient>();
        _clients.SetInitialization(httpClientUtil, CreateClient);
    }

    private static async ValueTask<PipedriveOpenApiClient> CreateClient(IPipedriveOpenApiHttpClient httpClientUtil, string apiKey, CancellationToken token)
    {
        HttpClient httpClient = await httpClientUtil.Get(apiKey, token).NoSync();

        var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient)
        {
            BaseUrl = httpClient.BaseAddress!.ToString().TrimEnd('/')
        };

        return new PipedriveOpenApiClient(requestAdapter);
    }

    public ValueTask<PipedriveOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration.GetStringStrict("Pipedrive:ApiKey");

        return Get(apiKey, cancellationToken);
    }

    public ValueTask<PipedriveOpenApiClient> Get(string apiKey, CancellationToken cancellationToken = default)
    {
        return _clients.Get(apiKey, cancellationToken);
    }

    public void Dispose()
    {
        _clients.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _clients.DisposeAsync();
    }
}
