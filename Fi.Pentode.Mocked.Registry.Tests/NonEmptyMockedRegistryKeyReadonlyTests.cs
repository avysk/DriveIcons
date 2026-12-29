using Fi.Pentode.Registry.Lib;
using Microsoft.Win32;

namespace Fi.Pentode.Mocked.Registry.Tests;

// MockedRegistryKey shares its dictionaries across instances.
[Collection("MockedRegistry")]
public class NonEmptyMockedRegistryKeyReadonlyTests
{
    private readonly MockedRegistryKey root = new(
        "root",
        new Dictionary<string, string[]>
        {
            ["root"] = new[] { @"root\child", @"root\name" },
            [@"root\child"] = new[] { @"root\child\name" }
        },
        new Dictionary<string, object>
        {
            [@"root\name"] = "parent",
            [@"root\child\name"] = "nested"
        }
    );

    [Fact]
    public void SubKeysAndValuesAreEnumeratedSeparately()
    {
        Assert.Equal(@"root\child", Assert.Single(this.root.SubKeyNames));
        Assert.Equal(@"root\name", Assert.Single(this.root.ValueNames));
    }

    [Fact]
    public void MissingValueReturnsTheSuppliedDefault()
    {
        var fallback = new object();
        Assert.Same(fallback, this.root.GetValue("missing", fallback));
        Assert.Equal(RegistryValueKind.None, this.root.GetValueKind("missing"));
    }

    [Fact]
    public void OpenSubKeyReadsItsOwnValuesAndRemainsReadonly()
    {
        using var child = this.root.OpenSubKey("child");
        Assert.Equal("parent", this.root.GetValue("name", null));
        Assert.Equal("nested", child.GetValue("name", null));
        Assert.Equal(RegistryValueKind.String, child.GetValueKind("name"));
        Assert.Throws<RegistryException>(() => child.CreateSubKey("new"));
    }

    [Fact]
    public void FailedDeletionLeavesTheSubKeyIntact()
    {
        Assert.Throws<RegistryException>(
            () => this.root.DeleteSubKeyTree("child")
        );
        using var child = this.root.OpenSubKey("child");
        Assert.Equal("nested", child.GetValue("name", null));
    }
}
