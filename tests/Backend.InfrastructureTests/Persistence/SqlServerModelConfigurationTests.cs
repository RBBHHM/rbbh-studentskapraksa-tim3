using Microsoft.EntityFrameworkCore;
using RBBH.CollateralAppraisal.Domain.Codebooks;
using RBBH.CollateralAppraisal.Domain.Orders;
using RBBH.CollateralAppraisal.Infrastructure.Persistence;
using Xunit;

namespace RBBH.CollateralAppraisal.Infrastructure.Tests.Persistence;

public sealed class SqlServerModelConfigurationTests
{
    [Fact]
    public void Model_UsesOnlySqlServerTypesAndFiltersForCodebooks()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(
                "Server=localhost;Database=PropertyValuation_ModelTest;Integrated Security=true;TrustServerCertificate=true")
            .Options;

        using var db = new ApplicationDbContext(options);
        var codebook = db.Model.FindEntityType(typeof(Codebook))!;
        var value = db.Model.FindEntityType(typeof(CodebookValue))!;

        Assert.Equal("datetime2", codebook.FindProperty(nameof(Codebook.CreatedAt))!.GetColumnType());
        Assert.Equal("datetime2", codebook.FindProperty(nameof(Codebook.UpdatedAt))!.GetColumnType());
        Assert.Equal("datetime2", codebook.FindProperty(nameof(Codebook.DeletedAt))!.GetColumnType());
        Assert.Contains(codebook.GetIndexes(), index => index.GetFilter() == "[DeletedAt] IS NULL");
        Assert.Contains(value.GetIndexes(), index => index.GetFilter() == "[DeletedAt] IS NULL");
    }

    [Fact]
    public void Model_DefinesPrecisionForEveryAppraisalOrderDecimal()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(
                "Server=localhost;Database=PropertyValuation_ModelTest;Integrated Security=true;TrustServerCertificate=true")
            .Options;

        using var db = new ApplicationDbContext(options);
        var order = db.Model.FindEntityType(typeof(AppraisalOrder))!;

        AssertPrecision(order.FindProperty(nameof(AppraisalOrder.AppraisalFee))!);
        AssertPrecision(order.FindProperty(nameof(AppraisalOrder.SquareMetersCommercial))!);
        AssertPrecision(order.FindProperty(nameof(AppraisalOrder.SquareMetersResidential))!);
    }

    private static void AssertPrecision(Microsoft.EntityFrameworkCore.Metadata.IProperty property)
    {
        Assert.Equal(18, property.GetPrecision());
        Assert.Equal(2, property.GetScale());
        Assert.Equal("decimal(18,2)", property.GetColumnType());
    }
}
