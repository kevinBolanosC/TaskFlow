using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskFlow_API.Data;
using TaskFlow_API.Models;
using TaskFlow_API.Repository;
using TaskFlow_API.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectService, ProjectService>();

builder.Services.AddDbContext<TaskFlowDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddEntityFrameworkStores<TaskFlowDbContext>();


builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(
        new AutoValidateAntiforgeryTokenAttribute()
    );
});

builder.Services.AddAuthorization();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);

    options.SlidingExpiration = true;

    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

    options.Cookie.SameSite = SameSiteMode.Lax;
});



builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";

    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

    options.Cookie.SameSite = SameSiteMode.Lax;
});



// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();

app.UseStaticFiles();

app.UseAuthentication();

app.UseAuthorization();

app.MapIdentityApi<ApplicationUser>();

app.MapControllers();


app.MapGet("/register", (IWebHostEnvironment env) =>
{
    var path = Path.Combine(
        env.WebRootPath,
        "Views",
        "register.html"
    );

    return Results.File(path, "text/html");
});

app.MapGet("/projects", (HttpContext context, IWebHostEnvironment env) =>
{
    if (context.User.Identity?.IsAuthenticated != true)
    {
        return Results.Redirect("/");
    }

    context.Response.Headers.CacheControl = "no-store";

    var path = Path.Combine(
        env.ContentRootPath,
        "PrivateViews",
        "projects.html"
    );

    return Results.File(path, "text/html");
});



app.MapGet("/projects/{id:int}", (HttpContext context, IWebHostEnvironment env) =>
{
    if (context.User.Identity?.IsAuthenticated != true)
    {
        return Results.Redirect("/");
    }

    context.Response.Headers.CacheControl = "no-store";

    var path = Path.Combine(
        env.ContentRootPath,
        "PrivateViews",
        "project.html"
    );

    return Results.File(path, "text/html");
});

app.MapGet("/tasks", (HttpContext context, IWebHostEnvironment env) =>
{
    if (context.User.Identity?.IsAuthenticated != true)
    {
        return Results.Redirect("/");
    }

    context.Response.Headers.CacheControl = "no-store";

    var path = Path.Combine(
        env.ContentRootPath,
        "PrivateViews",
        "tasks.html"
    );

    return Results.File(path, "text/html");
});



app.MapPost("/logout", async (
    HttpContext context,
    IAntiforgery antiforgery,
    SignInManager<ApplicationUser> signInManager) =>
{
    if (!await antiforgery.IsRequestValidAsync(context))
    {
        return Results.BadRequest(new
        {
            message = "Token CSRF inválido."
        });
    }

    await signInManager.SignOutAsync();

    return Results.NoContent();
})
.RequireAuthorization();


app.MapGet("/api/csrf-token", (
    HttpContext context,
    IAntiforgery antiforgery) =>
{
    var tokens = antiforgery.GetAndStoreTokens(context);

    return Results.Ok(new
    {
        token = tokens.RequestToken
    });
})
.RequireAuthorization();


app.Run();


public partial class Program { }