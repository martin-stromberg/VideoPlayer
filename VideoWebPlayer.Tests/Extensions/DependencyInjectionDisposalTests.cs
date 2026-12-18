using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace VideoWebPlayer.Tests.Extensions;

public sealed class DependencyInjectionDisposalTests
{
    [Fact]
    public void ScopeDispose_TwoThrowingServices_DisposesBothAndAggregatesExceptions()
    {
        var services = new ServiceCollection();
        services.AddScoped<FirstThrowingDisposable>();
        services.AddScoped<SecondThrowingDisposable>();

        using var provider = services.BuildServiceProvider();
        var scope = provider.CreateScope();
        var first = scope.ServiceProvider.GetRequiredService<FirstThrowingDisposable>();
        var second = scope.ServiceProvider.GetRequiredService<SecondThrowingDisposable>();

        var exception = Assert.Throws<AggregateException>(() => scope.Dispose());

        Assert.True(first.Disposed);
        Assert.True(second.Disposed);
        Assert.Equal(2, exception.InnerExceptions.Count);
        Assert.Contains(exception.InnerExceptions, error => error.Message == FirstThrowingDisposable.ErrorMessage);
        Assert.Contains(exception.InnerExceptions, error => error.Message == SecondThrowingDisposable.ErrorMessage);
    }

    private sealed class FirstThrowingDisposable : IDisposable
    {
        public const string ErrorMessage = "first disposal failure";

        public bool Disposed { get; private set; }

        public void Dispose()
        {
            Disposed = true;
            throw new InvalidOperationException(ErrorMessage);
        }
    }

    private sealed class SecondThrowingDisposable : IDisposable
    {
        public const string ErrorMessage = "second disposal failure";

        public bool Disposed { get; private set; }

        public void Dispose()
        {
            Disposed = true;
            throw new InvalidOperationException(ErrorMessage);
        }
    }
}
