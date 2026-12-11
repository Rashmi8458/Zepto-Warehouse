
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Sku { get; set; } = "";
    public double Price { get; set; }
    public int StockQuantity { get; set; }
    public int CreatedByUserId { get; set; } = 1;
}
enum UserRole
{
    ADMIN,
    STAFF
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
}

public static class StoreService
{
    public static void Initialize(string? connectionString)
    {
        DatabaseConfig.ConnectionString = connectionString ?? "";
    }

    public static string AddProduct(Product p)
    {
        if (p.StockQuantity < 1 || p.Price < 1)
        {
            throw new Exception("Price and stock quantity must be at least 1.");
        }

        // Check user existence
        int userCount = ProductRepository.CheckUserExists(p.CreatedByUserId);
        if (userCount == 0)
        {
            throw new Exception("User with ID " + p.CreatedByUserId + " does not exist.");
        }

        // Check SKU uniqueness
        int count = ProductRepository.CheckSkuExists(p.Sku);
        if (count > 0)
        {
            throw new Exception("Product with this SKU already exists");
        }

        p.Id = ProductRepository.InsertProduct(p);

        return "Product " + p.Name + " added. Price: " + p.Price + ", ID: " + p.Id;
    }
}

public static class UserService
{
    public static void Initialize(string? connectionString)
    {
        DatabaseConfig.ConnectionString = connectionString ?? "";
    }

    public static string AddUser(User u)
    {
        if (string.IsNullOrWhiteSpace(u.Name) || string.IsNullOrWhiteSpace(u.Email))
        {
            throw new Exception("Name and Email are required.");
        }

        string role_parsed = u.Role?.Trim().ToUpper() ?? "";

        if (role_parsed != UserRole.ADMIN.ToString() && role_parsed != UserRole.STAFF.ToString())
        {
            throw new Exception("Enter a valid role admin/staff");
        }

        int count = UserRepository.CheckEmailExists(u.Email);
        if (count > 0)
        {
            throw new Exception("User with this email already exists.");
        }

        u.Id = UserRepository.InsertUser(u, role_parsed);

        return "User " + u.Name + " added successfully with ID: " + u.Id;
    }

    public static List<User> GetAllUsers()
    {
        return UserRepository.GetAllUsers();
    }

    public static User GetUserById(int id)
    {
        var user = UserRepository.GetUserById(id);
        if (user == null)
        {
            throw new Exception("User with ID " + id + " was not found.");
        }
        return user;
    }

    public static string UpdateUser(int id, User u)
    {
        if (string.IsNullOrWhiteSpace(u.Name) || string.IsNullOrWhiteSpace(u.Email))
        {
            throw new Exception("Name and Email are required to update.");
        }

        int rowsAffected = UserRepository.UpdateUser(id, u);
        if (rowsAffected == 0)
        {
            throw new Exception("Cannot update: User with ID " + id + " does not exist.");
        }

        return "User ID " + id + " updated successfully.";
    }

    public static string DeleteUser(int id)
    {
        int productCount = UserRepository.CountProductsByUserId(id);
        if (productCount > 0)
        {
            throw new Exception("Cannot delete this user because they have created products in the database!");
        }

        int rowsAffected = UserRepository.DeleteUser(id);
        if (rowsAffected == 0)
        {
            throw new Exception("Cannot delete: User with ID " + id + " was not found.");
        }

        return "User ID " + id + " deleted successfully.";
    }
}