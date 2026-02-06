using EmployeManagement.Models;
using EmployeManagement.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSingleton<EmployeeStore>();
const string jwtKey = "super_secret_key_please_change_123456";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "EmployeManagement",
            ValidAudience = "EmployeManagement",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/auth/login", (LoginRequest? request) =>
{
    if (request is null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest(new { message = "Username and password are required." });
    }

    var users = new Dictionary<string, (string Password, string Role, string Name)>(StringComparer.OrdinalIgnoreCase)
    {
        ["admin"] = ("Admin@123", "Admin", "Admin User"),
        ["employee"] = ("Employee@123", "Employee", "Employee User")
    };

    if (!users.TryGetValue(request.Username, out var user) || user.Password != request.Password)
    {
        return Results.Unauthorized();
    }

    var claims = new[]
    {
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Role, user.Role)
    };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
        issuer: "EmployeManagement",
        audience: "EmployeManagement",
        claims: claims,
        expires: DateTime.UtcNow.AddHours(2),
        signingCredentials: credentials);

    var response = new AuthResponse
    {
        Token = new JwtSecurityTokenHandler().WriteToken(token),
        Role = user.Role,
        Name = user.Name
    };

    return Results.Ok(response);
});

app.MapGet("/api/employees", (EmployeeStore store) => Results.Ok(store.GetAll()))
    .RequireAuthorization();
app.MapGet("/api/employees/{id:int}", (EmployeeStore store, int id) =>
{
    var employee = store.GetById(id);
    return employee is null ? Results.NotFound() : Results.Ok(employee);
}).RequireAuthorization();
app.MapPost("/api/employees", (EmployeeStore store, Employee request) =>
{
    var created = store.Add(request);
    return Results.Created($"/api/employees/{created.Id}", created);
}).RequireAuthorization();
app.MapPut("/api/employees/{id:int}", (EmployeeStore store, int id, Employee request) =>
    store.Update(id, request) ? Results.NoContent() : Results.NotFound())
    .RequireAuthorization();
app.MapDelete("/api/employees/{id:int}", (EmployeeStore store, int id) =>
    store.Delete(id) ? Results.NoContent() : Results.NotFound())
    .RequireAuthorization();

app.MapRazorPages();

app.Run();
