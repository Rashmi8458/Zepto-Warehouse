using Xunit;

public class UserValidationInlineDataTests
{
    [Theory]
    [InlineData("", "admin@example.com")]
    [InlineData("   ", "staff@example.com")]
    [InlineData("Admin User", "")]
    [InlineData("Admin User", "   ")]
    public void AddUser_WhenNameOrEmailIsBlank_ShouldThrowException(
        string name,
        string email)
    {
        var user = new User
        {
            Name = name,
            Email = email,
            Role = "ADMIN"
        };

        var exception = Assert.Throws<Exception>(() => UserService.AddUser(user));

        Assert.Equal("Name and Email are required.", exception.Message);
    }

    [Theory]
    [InlineData("MANAGER")]
    [InlineData("USER")]
    [InlineData("customer")]
    [InlineData("")]
    public void AddUser_WhenRoleIsInvalid_ShouldThrowException(string role)
    {
        var user = new User
        {
            Name = "Test User",
            Email = "test@example.com",
            Role = role
        };

        var exception = Assert.Throws<Exception>(() => UserService.AddUser(user));

        Assert.Equal("Enter a valid role admin/staff", exception.Message);
    }
}
