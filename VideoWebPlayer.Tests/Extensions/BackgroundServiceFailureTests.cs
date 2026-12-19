using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace VideoWebPlayer.Tests.Extensions;

public sealed class BackgroundServiceFailureTests
{
    [Fact]
    public async Task RunAsync_BackgroundServiceFails_ThrowsOriginalException()
    {
        using var host = new HostBuilder()
            .ConfigureServices(services => services.AddHostedService<FailingBackgroundService>())
            .Build();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => host.RunAsync(TestContext.Current.CancellationToken));

        Assert.Equal(FailingBackgroundService.ErrorMessage, exception.Message);
    }

    private sealed class FailingBackgroundService : BackgroundService
    {
        public const string ErrorMessage = "controlled background service failure";

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Yield();
            throw new InvalidOperationException(ErrorMessage);
        }
    }
}
