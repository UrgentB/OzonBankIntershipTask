using Xunit;
using OzonBankInternshipTask.Utils;

namespace OzonBankInternshipTask.Tests.Utils;

public class HashHelperTests
{
    [Fact]
    public void ToSha256_WithValidInput_ReturnsByteArray()
    {
        var input = "test-string";
        
        var result = HashHelper.ToSha256(input);
        
        Assert.NotNull(result);
        Assert.IsType<byte[]>(result);
        Assert.Equal(32, result.Length);
    }

    [Fact]
    public void ToSha256_WithSameInput_ReturnsConsistentHash()
    {
        var input = "test-string";
        
        var hash1 = HashHelper.ToSha256(input);
        var hash2 = HashHelper.ToSha256(input);
        
        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void ToSha256_WithDifferentInput_ReturnsDifferentHash()
    {
        var input1 = "test-string-1";
        var input2 = "test-string-2";
        
        var hash1 = HashHelper.ToSha256(input1);
        var hash2 = HashHelper.ToSha256(input2);
        
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void ToSha256_WithEmptyString_ReturnsValidHash()
    {
        var input = "";
        
        var result = HashHelper.ToSha256(input);
        
        Assert.NotNull(result);
        Assert.Equal(32, result.Length);
    }
}
