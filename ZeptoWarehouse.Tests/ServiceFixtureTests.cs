using Xunit;

public sealed class ServiceTestFixture : IDisposable
{
    public Product ValidProductTemplate { get; } = new()
    {
        Name = "Fixture Product",
        Sku = "FIXTURE-SKU",
        Price = 99.50,
        StockQuantity = 25,
        CreatedByUserId = 1
    };

    public User ValidUserTemplate { get; } = new()
    {
        Name = "Fixture User",
        Email = "fixture@example.com",
        Role = "STAFF"
    };

    public void Dispose()
    {
    }
}

public class ServiceFixtureTests : IClassFixture<ServiceTestFixture>
{
    private readonly ServiceTestFixture _fixture;

    public ServiceFixtureTests(ServiceTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void AddProduct_WhenFixtureProductHasZeroStock_ShouldThrowBeforeDatabaseLookup()
    {
        var product = new Product
        {
            Name = _fixture.ValidProductTemplate.Name,
            Sku = _fixture.ValidProductTemplate.Sku,
            Price = _fixture.ValidProductTemplate.Price,
            StockQuantity = 0,
            CreatedByUserId = _fixture.ValidProductTemplate.CreatedByUserId
        };

        var exception = Assert.Throws<Exception>(() => StoreService.AddProduct(product));

        Assert.Equal("Price and stock quantity must be at least 1.", exception.Message);
    }

    [Fact]
    public void AddUser_WhenFixtureTemplateHasBlankName_ShouldThrowBeforeDatabaseLookup()
    {
        var user = new User
        {
            Name = "",
            Email = _fixture.ValidUserTemplate.Email,
            Role = _fixture.ValidUserTemplate.Role
        };

        var exception = Assert.Throws<Exception>(() => UserService.AddUser(user));

        Assert.Equal("Name and Email are required.", exception.Message);
    }

    [Fact]
    public void UpdateUser_WhenFixtureTemplateHasBlankEmail_ShouldThrowValidationException()
    {
        var user = new User
        {
            Name = _fixture.ValidUserTemplate.Name,
            Email = " ",
            Role = _fixture.ValidUserTemplate.Role
        };

        var exception = Assert.Throws<Exception>(() => UserService.UpdateUser(1, user));

        Assert.Equal("Name and Email are required to update.", exception.Message);
    }
}
