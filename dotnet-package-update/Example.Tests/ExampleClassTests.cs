using Example.Core;

namespace Example.Tests;

public class ExampleClassTests
{
    [Fact]
    public void IsNotDefault()
    {
        var c = new ExampleClass();
        Assert.NotEqual(default, c.GetCurrentTime());
    }
}
