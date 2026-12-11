using DotnetApi.Api;

namespace DotnetApi.UnitTests;

public class InMemoryItemStoreTests
{
    [Fact]
    public void Add_AssignsIncrementingIds()
    {
        var store = new InMemoryItemStore();
        Assert.Equal(1, store.Add("a").Id);
        Assert.Equal(2, store.Add("b").Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_RejectsBlankNames(string name) =>
        Assert.Throws<ArgumentException>(() => new InMemoryItemStore().Add(name));
}
