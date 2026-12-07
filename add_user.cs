/*var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapPost("/user", AddUserHandler);
static object AddUserHandler(User u)
{
    var message = UserService.AddUser(u);
    if (message.StartsWith("Error"))
    {
        return Results.BadRequest(message);
    }
    return Results.Ok(message);
}
public class UserService
{
    private static List<User> users = new();
    public static string AddUser(User u)
    {
        foreach(User user in users)
        {
            if (u.email.ToLower() == user.email.ToLower())
            {
                return "Error:User already exists with this email";
            }
           
        }
        if (u.Role != Role.ADMIN && u.Role != Role.STAFF)
        {
            return "Error:Invalid 
        }
        u.ID = users.Count + 1;
        users.Add(u);
        return $"User {u.Name} added with Email {u.email} and ID {u.ID} ";


    }
}
enum Role
{
    ADMIN,
    STAFF
}
public class User
{
    public int ID;
    public string Name{ get; set; }
    public string email;
    public string Role { get; set; }



}*/