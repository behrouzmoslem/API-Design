using DesignPatternsDemo.Patterns.Singleton;
using Xunit;

namespace DesignPatternsDemo.Tests.Singleton;

public class SingletonTests
{
    [Fact]
    public void GoodSingleton_ReturnsSameInstance()
    {
        var instance1 = GoodSingleton.Instance;
        var instance2 = GoodSingleton.Instance;

        Assert.Same(instance1, instance2);
    }

    [Fact]
    public void GoodSingleton_IsNotNull()
    {
        var instance = GoodSingleton.Instance;

        Assert.NotNull(instance);
    }

    [Fact]
    public void GoodSingleton_DoWork_DoesNotThrow()
    {
        var instance = GoodSingleton.Instance;

        var exception = Record.Exception(() => instance.DoWork());

        Assert.Null(exception);
    }

    [Fact]
    public async Task GoodSingleton_ConcurrentAccess_ReturnsSameInstance()
    {
        GoodSingleton? instance1 = null;
        GoodSingleton? instance2 = null;

        var t1 = Task.Run(() => instance1 = GoodSingleton.Instance);
        var t2 = Task.Run(() => instance2 = GoodSingleton.Instance);

        await Task.WhenAll(t1, t2);

        Assert.NotNull(instance1);
        Assert.NotNull(instance2);
        Assert.Same(instance1, instance2);
    }
}
