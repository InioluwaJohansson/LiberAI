using System;
using LiberAI.Implementations.Services;
using Xunit;

namespace LiberAI.Implementations.Services.Tests;

public class CustomerServiceTests
{
    [Fact]
    public async Task DeleteAccount_Should_()
    {
        // Arrange
        var sut = new CustomerService();

        // Act
        var result = await sut.DeleteAccount(1);

        // Assert
        Assert.NotNull(result);
    }
}