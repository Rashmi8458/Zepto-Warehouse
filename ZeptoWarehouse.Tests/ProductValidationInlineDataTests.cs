using Xunit;

public class ProductValidationInlineDataTests
{
    [Theory]
    [InlineData(0, 10)]
    [InlineData(-5, 10)]
    [InlineData(20, 0)]
    [InlineData(20, -3)]
    public void AddProduct_WhenPriceOrStockIsLessThanOne_ShouldThrowException(
        double price,
        int stockQuantity)
    {
        var product = new Product
        {
            Name = "Test Product",
            Sku = $"TEST-{Guid.NewGuid()}",
            Price = price,
            StockQuantity = stockQuantity
        };

        var exception = Assert.Throws<Exception>(() => StoreService.AddProduct(product));

        Assert.Equal("Price and stock quantity must be at least 1.", exception.Message);
    }
}
