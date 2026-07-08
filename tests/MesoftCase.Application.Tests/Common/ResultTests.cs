using MesoftCase.Application.Common.Messages;
using MesoftCase.Application.Common.Results;

namespace MesoftCase.Application.Tests.Common;

public sealed class ResultTests
{
    [Fact]
    public void Success_WithData_ExposesDataAndMessage()
    {
        var result = Result<string>.Success("payload", "Operation completed.");

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal("payload", result.Data);
        Assert.Equal("Operation completed.", result.Message);
        Assert.Null(result.ErrorCode);
        Assert.Equal(Error.None, result.Error);
    }

    [Fact]
    public void Failure_WithError_ExposesMessageAndCode()
    {
        var error = new Error(
            "Cart.InvalidQuantity",
            MessageType.CartInvalidQuantity,
            10);

        var result = Result<int>.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal("Cart.InvalidQuantity", result.Message);
        Assert.Equal("Cart.InvalidQuantity", result.ErrorCode);
        Assert.Equal(MessageType.CartInvalidQuantity, result.Error.MessageType);
        Assert.Equal(10, Assert.Single(result.Error.MessageArgs));
        Assert.Equal(error, result.Error);
        Assert.Throws<InvalidOperationException>(() => result.Data);
    }
}
