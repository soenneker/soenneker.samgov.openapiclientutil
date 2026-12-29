using Soenneker.SamGov.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.SamGov.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface ISamGovOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached SamGov client.</summary>
    ValueTask<SamGovOpenApiClient> Get(CancellationToken cancellationToken = default);
}
