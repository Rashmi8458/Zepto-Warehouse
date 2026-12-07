
using Microsoft.Data.SqlClient;

public static class DatabaseConfig
{
    public static string ConnectionString = @"Server=np:\\.\pipe\LOCALDB#B5ED19D8\tsql\query;Database=InventoryDb;Trusted_Connection=True;TrustServerCertificate=True;";
}

public static class ProductRepository
{
    public static int CheckUserExists(int userId)
    {
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        SqlCommand checkUserCmd = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE id = @user_id", con);
        checkUserCmd.Parameters.AddWithValue("@user_id", userId);
        con.Open();
        return Convert.ToInt32(checkUserCmd.ExecuteScalar());
    }

    public static int CheckSkuExists(string sku)
    {
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Product WHERE Sku = @sku", con);
        checkCmd.Parameters.AddWithValue("@sku", sku);
        con.Open();
        return Convert.ToInt32(checkCmd.ExecuteScalar());
    }

    public static int InsertProduct(Product p)
    {
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        string insertQuery = "INSERT INTO Product (name, sku, price, stock_quantity, created_by_user_id) VALUES (@name, @sku, @price, @stock, @user_id); SELECT SCOPE_IDENTITY();";
        SqlCommand cmd = new SqlCommand(insertQuery, con);
        cmd.Parameters.AddWithValue("@name", p.Name);
        cmd.Parameters.AddWithValue("@sku", p.Sku);
        cmd.Parameters.AddWithValue("@price", p.Price);
        cmd.Parameters.AddWithValue("@stock", p.StockQuantity);
        cmd.Parameters.AddWithValue("@user_id", p.CreatedByUserId);
        con.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}

public static class UserRepository
{
    public static int CheckEmailExists(string email)
    {
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        con.Open();
        SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE email = @email", con);
        checkCmd.Parameters.AddWithValue("@email", email);
        return Convert.ToInt32(checkCmd.ExecuteScalar());
    }

    public static int InsertUser(User u, string role)
    {
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        con.Open();
        string insertQuery = @"
            INSERT INTO [User] (name, email, role) 
            VALUES (@name, @email, @role);
            SELECT SCOPE_IDENTITY();";

        SqlCommand cmd = new SqlCommand(insertQuery, con);
        cmd.Parameters.AddWithValue("@name", u.Name);
        cmd.Parameters.AddWithValue("@email", u.Email);
        cmd.Parameters.AddWithValue("@role", role);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static List<User> GetAllUsers()
    {
        List<User> userList = new List<User>();
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        SqlCommand cmd = new SqlCommand("SELECT id, name, email, role FROM [User]", con);
        con.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            User u = new User();
            u.Id = Convert.ToInt32(reader["id"]);
            u.Name = reader["name"].ToString() ?? "";
            u.Email = reader["email"].ToString() ?? "";
            u.Role = reader["role"].ToString() ?? "";
            userList.Add(u);
        }
        return userList;
    }

    public static User? GetUserById(int id)
    {
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        SqlCommand cmd = new SqlCommand("SELECT id, name, email, role FROM [User] WHERE id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        con.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            User u = new User();
            u.Id = Convert.ToInt32(reader["id"]);
            u.Name = reader["name"].ToString() ?? "";
            u.Email = reader["email"].ToString() ?? "";
            u.Role = reader["role"].ToString() ?? "";
            return u;
        }
        return null;
    }

    public static int UpdateUser(int id, User u)
    {
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        string updateQuery = "UPDATE [User] SET name = @name, email = @email, role = @role WHERE id = @id";
        SqlCommand cmd = new SqlCommand(updateQuery, con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", u.Name);
        cmd.Parameters.AddWithValue("@email", u.Email);
        cmd.Parameters.AddWithValue("@role", u.Role);
        con.Open();
        return cmd.ExecuteNonQuery();
    }

    public static int CountProductsByUserId(int userId)
    {
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        con.Open();
        SqlCommand checkProductCmd = new SqlCommand("SELECT COUNT(*) FROM Product WHERE created_by_user_id = @id", con);
        checkProductCmd.Parameters.AddWithValue("@id", userId);
        return Convert.ToInt32(checkProductCmd.ExecuteScalar());
    }

    public static int DeleteUser(int id)
    {
        using SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("DELETE FROM [User] WHERE id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery();
    }
}