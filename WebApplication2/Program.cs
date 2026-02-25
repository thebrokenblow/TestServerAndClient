using WebApplication2;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<List<User>>();
builder.Services.AddSingleton<UserService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// ============= API ENDPOINTS =============

/// <summary>
/// GET: получение всех пользователей
/// </summary>
app.MapGet("/users", (UserService userService) =>
{
    var users = userService.GetAll();

    return Results.Ok(users);
})
.WithName("GetUsers");

/// <summary>
/// GET: получение пользователя по ID
/// </summary>
app.MapGet("/users/{id}", (int id, UserService userService) =>
{
    var user = userService.GetById(id);

    return Results.Ok(user);
})
.WithName("GetUserById");

/// <summary>
/// POST: создание нового пользователя
/// </summary>
app.MapPost("/users", (User user, UserService userService) =>
{
    userService.Create(user);
    return Results.Created();
})
.WithName("CreateUser");

/// <summary>
/// PUT: обновление пользователя
/// </summary>
app.MapPut("/users/{id}", (int id, User updatedUser, UserService userService) =>
{
    userService.Update(id, updatedUser);
    return Results.Ok();
})
.WithName("UpdateUser");

/// <summary>
/// DELETE: удаление пользователя
/// </summary>
app.MapDelete("/users/{id}", (int id, UserService userService) =>
{
    userService.Delete(id);
    return Results.Ok();
})
.WithName("DeleteUser");


app.Run();