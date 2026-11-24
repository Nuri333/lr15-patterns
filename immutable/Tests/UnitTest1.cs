using ImmutableDemo;
using Xunit;

namespace ImmutableDemo.Tests;

public class DocumentTests
{
    [Fact]
    public void Mutable_Document_Overwrites_Old_Text()
    {
        var doc = new MutableDocument("Первая версия");
        var snapshotRef = doc;

        doc.SetText("Вторая версия");

        Assert.Equal("Вторая версия", doc.Text);
        Assert.Equal("Вторая версия", snapshotRef.Text);
    }

    [Fact]
    public void Immutable_Document_Keeps_Old_Text_Available()
    {
        var original = new ImmutableDocument("Первая версия");
        var updated = original.WithText("Вторая версия");

        Assert.Equal("Первая версия", original.Text);
        Assert.Equal("Вторая версия", updated.Text);
    }
}
