using System.Threading.Tasks;
using Soenneker.SamGov.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.SamGov.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class SamGovOpenApiClientUtilTests : HostedUnitTest
{
    private readonly ISamGovOpenApiClientUtil _openapiclientutil;

    public SamGovOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<ISamGovOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.V2.Search.ToGetRequestInformation(q => { q.QueryParameters.Limit = "10"; q.QueryParameters.Offset = "0"; q.QueryParameters.PostedFrom = "12/01/2026"; q.QueryParameters.PostedTo = "12/05/2026"; });
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/v2/search?limit=10&offset=0&postedFrom=12%2F01%2F2026&postedTo=12%2F05%2F2026");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
