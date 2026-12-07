using Xunit;

public class StoreAndUserServiceTests
{
    // -------------------------------------------------------------
    // StoreService Tests
    // -------------------------------------------------------------

    [Fact]
    public void AddProduct_WhenPriceIsLessThanOne_ShouldThrowException()
    {
        var product = new Product
        {
            Name = "Milk",
            Sku = "MILK-01",
            Price = 0,
            StockQuantity = 10
        };

        var ex = Assert.Throws<Exception>(() => StoreService.AddProduct(product));
        Assert.Equal("Price and stock quantity must be at least 1.", ex.Message);
    }

    [Fact]
    public void AddProduct_WhenStockQuantityIsLessThanOne_ShouldThrowException()
    {
        var product = new Product
        {
            Name = "Bread",
            Sku = "BREAD-01",
            Price = 40,
            StockQuantity = 0
        };

        var ex = Assert.Throws<Exception>(() => StoreService.AddProduct(product));
        Assert.Equal("Price and stock quantity must be at least 1.", ex.Message);
    }

    // -------------------------------------------------------------
    // UserService Tests
    // -------------------------------------------------------------

    [Fact]
    public void AddUser_WhenNameIsEmpty_ShouldThrowException()
    {
        var user = new User
        {
            Name = "",
            Email = "test@example.com",
            Role = "ADMIN"
        };

        var ex = Assert.Throws<Exception>(() => UserService.AddUser(user));
        Assert.Equal("Name and Email are required.", ex.Message);
    }

    [Fact]
    public void AddUser_WhenEmailIsEmpty_ShouldThrowException()
    {
        var user = new User
        {
            Name = "Rahul",
            Email = "   ",
            Role = "ADMIN"
        };

        var ex = Assert.Throws<Exception>(() => UserService.AddUser(user));
        Assert.Equal("Name and Email are required.", ex.Message);
    }

    [Fact]
    public void AddUser_WhenRoleIsInvalid_ShouldThrowException()
    {
        var user = new User
        {
            Name = "Priya",
            Email = "priya@example.com",
            Role = "INVALID_ROLE"
        };

        var ex = Assert.Throws<Exception>(() => UserService.AddUser(user));
        Assert.Equal("Enter a valid role admin/staff", ex.Message);
    }

    [Fact]
    public void UpdateUser_WhenNameOrEmailIsBlank_ShouldThrowException()
    {
        var user = new User
        {
            Name = "",
            Email = "update@example.com",
            Role = "STAFF"
        };

        var ex = Assert.Throws<Exception>(() => UserService.UpdateUser(1, user));
        Assert.Equal("Name and Email are required to update.", ex.Message);
    }
}