var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Read connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Pass connection string to your services
StoreService.Initialize(connectionString);
UserService.Initialize(connectionString);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

ProductEndpoints.MapEndpoints(app);
UserEndpoints.MapEndpoints(app);

app.Run();

public class ProductEndpoints
{
    public static void MapEndpoints(WebApplication app)
    {
        app.MapPost("/products", (Product p) =>
        {
            try
            {
                string message = StoreService.AddProduct(p);
                return Results.Ok(message);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });
    }
}

public class UserEndpoints
{
    public static void MapEndpoints(WebApplication app)
    {
        // POST /users
        app.MapPost("/users", (User u) =>
        {
            try
            {
                string message = UserService.AddUser(u);
                return Results.Ok(message);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        // GET /users
        app.MapGet("/users", () =>
        {
            try
            {
                var users = UserService.GetAllUsers();
                return Results.Ok(users);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        // GET /users/{id}
        app.MapGet("/users/{id}", (int id) =>
        {
            try
            {
                var user = UserService.GetUserById(id);
                return Results.Ok(user);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        // PUT /users/{id}
        app.MapPut("/users/{id}", (int id, User u) =>
        {
            try
            {
                string message = UserService.UpdateUser(id, u);
                return Results.Ok(message);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        // DELETE /users/{id}
        app.MapDelete("/users/{id}", (int id) =>
        {
            try
            {
                string message = UserService.DeleteUser(id);
                return Results.Ok(message);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });
    }
}