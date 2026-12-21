using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Soenneker.Pipedrive.OpenApiClientUtil.Abstract;
using Soenneker.Pipedrive.OpenApiClientUtil.Registrars;

namespace Soenneker.Pipedrive.OpenApiClientUtil.Tests;

public sealed class ClientReuseTests
{
    [Test]
    public async Task Credential_changes_preserve_client_isolation(CancellationToken cancellationToken)
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["Pipedrive:ApiKey"] = "first";

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(config);
        services.AddPipedriveOpenApiClientUtilAsScoped();
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var util = scope.ServiceProvider.GetRequiredService<IPipedriveOpenApiClientUtil>();

        var first = await util.Get(cancellationToken);
        config["Pipedrive:ApiKey"] = "second";
        var second = await util.Get(cancellationToken);
        if (first == second || first != await util.Get("first", cancellationToken) || second != await util.Get("second", cancellationToken))
            throw new InvalidOperationException("Unexpected client after credential rotation.");
    }
}
