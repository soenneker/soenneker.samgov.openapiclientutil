using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.SamGov.HttpClients.Abstract;
using Soenneker.SamGov.OpenApiClientUtil.Abstract;
using Soenneker.SamGov.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.SamGov.OpenApiClientUtil;

public sealed class SamGovOpenApiClientUtil : ISamGovOpenApiClientUtil
{
    private readonly AsyncSingleton<SamGovOpenApiClient> _client;

    public SamGovOpenApiClientUtil(ISamGovOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<SamGovOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new SamGovOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<SamGovOpenApiClient> Get(CancellationToken cancellationToken = default)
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
