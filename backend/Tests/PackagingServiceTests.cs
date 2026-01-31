using TianJi.Application.Services;
using TianJi.Domain.Entities;
using TianJi.Domain.Services;
using Xunit;
using FluentAssertions;

namespace Bgl.Tests;

public class PackagingServiceTests
{
    private readonly IPackagingStrategy _packagingService;

    public PackagingServiceTests()
    {
        _packagingService = new PackagingService();
    }

    [Fact]
    public void CalculateOptimalPackages_WithValidData_ShouldReturnCorrectAllocation()
    {
        // Arrange
        var productCode = ProductCode.Create("CE");
        var quantity = 10;
        var packages = new[]
        {
            PackageOption.Create(ProductCode.Create("CE"), 3, Money.Create(15)),
            PackageOption.Create(ProductCode.Create("CE"), 5, Money.Create(20)),
            PackageOption.Create(ProductCode.Create("CE"), 9, Money.Create(30))
        };

        // Act
        var result = _packagingService.CalculateOptimalPackages(productCode, quantity, packages);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Allocations.Should().NotBeEmpty();
        result.TotalPackages.Should().Be(2); // 期望最少2个包裹：1个5件装 + 1个5件装
    }

    [Fact]
    public void CalculateOptimalPackages_WithAnotherExample_ShouldReturnCorrectAllocation()
    {
        // Arrange
        var productCode = ProductCode.Create("HM");
        var quantity = 14;
        var packages = new[]
        {
            PackageOption.Create(ProductCode.Create("HM"), 3, Money.Create(12)),
            PackageOption.Create(ProductCode.Create("HM"), 5, Money.Create(18)),
            PackageOption.Create(ProductCode.Create("HM"), 9, Money.Create(27))
        };

        // Act
        var result = _packagingService.CalculateOptimalPackages(productCode, quantity, packages);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Allocations.Should().NotBeEmpty();
        result.TotalPackages.Should().Be(2); // 期望最少2个包裹：1个9件装 + 1个5件装
    }

    [Fact]
    public void CalculateOptimalPackages_WithInvalidQuantity_ShouldReturnFailure()
    {
        // Arrange
        var productCode = ProductCode.Create("CE");
        var quantity = -5;
        var packages = new[] { PackageOption.Create(ProductCode.Create("CE"), 5, Money.Create(20)) };

        // Act
        var result = _packagingService.CalculateOptimalPackages(productCode, quantity, packages);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("需求数量必须大于0");
    }

    [Fact]
    public void CalculateOptimalPackages_WithNoAvailablePackages_ShouldReturnFailure()
    {
        // Arrange
        var productCode = ProductCode.Create("CE");
        var quantity = 10;
        var packages = new[] { PackageOption.Create(ProductCode.Create("HM"), 5, Money.Create(20)) }; // 不同产品代码

        // Act
        var result = _packagingService.CalculateOptimalPackages(productCode, quantity, packages);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("未找到产品");
    }

    [Fact]
    public void CalculateOptimalPackages_WithImpossibleCombination_ShouldReturnFailure()
    {
        // Arrange
        var productCode = ProductCode.Create("CE");
        var quantity = 7;
        var packages = new[] { PackageOption.Create(ProductCode.Create("CE"), 3, Money.Create(15)) }; // 只有3件装，无法组成7件

        // Act
        var result = _packagingService.CalculateOptimalPackages(productCode, quantity, packages);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("无法用现有包装规格满足");
    }

    [Fact]
    public void CalculateOptimalPackages_WithExactMatch_ShouldReturnSinglePackage()
    {
        // Arrange
        var productCode = ProductCode.Create("CE");
        var quantity = 5;
        var packages = new[] { PackageOption.Create(ProductCode.Create("CE"), 5, Money.Create(20)) };

        // Act
        var result = _packagingService.CalculateOptimalPackages(productCode, quantity, packages);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Allocations.Should().HaveCount(1);
        result.TotalPackages.Should().Be(1);
        var allocation = result.Allocations.First();
        allocation.Package.Size.Should().Be(5);
        allocation.Count.Should().Be(1);
    }

    [Fact]
    public void CalculateOptimalPackages_WithManyPackages_ShouldOptimizeCorrectly()
    {
        // Arrange
        var productCode = ProductCode.Create("HM");
        var quantity = 23;
        var packages = new[]
        {
            PackageOption.Create(ProductCode.Create("HM"), 3, Money.Create(12)),
            PackageOption.Create(ProductCode.Create("HM"), 5, Money.Create(18)),
            PackageOption.Create(ProductCode.Create("HM"), 9, Money.Create(27))
        };

        // Act
        var result = _packagingService.CalculateOptimalPackages(productCode, quantity, packages);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.TotalPackages.Should().BeLessOrEqualTo(5); // 应该能找到不超过5个包裹的解
    }

    [Fact]
    public void CalculateOptimalPackages_WithUnsolvableCase_ShouldReturnFailure()
    {
        // Arrange
        var productCode = ProductCode.Create("CE");
        var quantity = 4; // 4件商品，只有3,5,9件装，无法组合
        var packages = new[]
        {
            PackageOption.Create(ProductCode.Create("CE"), 3, Money.Create(15)),
            PackageOption.Create(ProductCode.Create("CE"), 5, Money.Create(20)),
            PackageOption.Create(ProductCode.Create("CE"), 9, Money.Create(30))
        };

        // Act
        var result = _packagingService.CalculateOptimalPackages(productCode, quantity, packages);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("无法用现有包装规格满足");
    }
}