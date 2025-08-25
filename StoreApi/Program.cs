using Application.Interfaces;
using Application.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Auth;
using Application.DTOs;
using StoreApi.Middleware;
using FluentValidation;
using Application.Validators;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS para el frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"] ?? string.Empty;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
        
        // Configurar eventos para manejar cookies
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.ContainsKey("jwt_token"))
                {
                    context.Token = context.Request.Cookies["jwt_token"];
                }
                return Task.CompletedTask;
            }
        };
    });

// Dependency Injection for Repositories and Services
builder.Services.AddScoped<Infrastructure.Data.DbConnectionFactory>();
builder.Services.AddScoped<Application.Interfaces.IUserRepository, Infrastructure.Repositories.UserRepository>();
builder.Services.AddScoped<Application.Interfaces.ISupplierRepository, Infrastructure.Repositories.SupplierRepository>();
builder.Services.AddScoped<Application.Interfaces.ICategoryRepository, Infrastructure.Repositories.CategoryRepository>();
builder.Services.AddScoped<Application.Interfaces.IProductRepository, Infrastructure.Repositories.ProductRepository>();
builder.Services.AddScoped<Application.Interfaces.IOrderRepository, Infrastructure.Repositories.OrderRepository>();
builder.Services.AddScoped<Application.Services.UserService>();
builder.Services.AddScoped<Application.Services.SupplierService>();
builder.Services.AddScoped<Application.Services.CategoryService>();
builder.Services.AddScoped<Application.Services.ProductService>();
builder.Services.AddScoped<Application.Services.OrderService>();
builder.Services.AddScoped<Infrastructure.Auth.JwtService>();

// Middleware de manejo de errores
builder.Services.AddTransient<StoreApi.Middleware.ErrorHandlingMiddleware>();

// FluentValidation
builder.Services.AddFluentValidation(fv =>
{
    fv.RegisterValidatorsFromAssemblyContaining<Application.Validators.ProductDtoValidator>();
});
builder.Services.AddValidatorsFromAssemblyContaining<ProductDtoValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseMiddleware<StoreApi.Middleware.ErrorHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

// Endpoint de login
app.MapPost("/auth/login", async (Application.DTOs.LoginDto loginDto, Application.Services.UserService userService, Infrastructure.Auth.JwtService jwtService, HttpContext context) =>
{
    // Validar credenciales (en producción usar hash de contraseña)
    var user = await userService.GetByUsernameAsync(loginDto.Username);
    if (user == null || user.PasswordHash != loginDto.Password) // En producción comparar hashes
    {
        return Results.Unauthorized();
    }

    var token = jwtService.GenerateToken(user);
    
    // Configurar cookie HTTP-only
    var cookieOptions = new CookieOptions
    {
        HttpOnly = true,
        Secure = false, // Cambiar a true en producción con HTTPS
        SameSite = SameSiteMode.Strict,
        Expires = DateTime.UtcNow.AddHours(2)
    };
    
    context.Response.Cookies.Append("jwt_token", token, cookieOptions);
    
    return Results.Ok(new { message = "Login successful", user = new { id = user.Id, username = user.Username, email = user.Email } });
})
.WithName("Login")
.WithOpenApi();

// Endpoint de logout
app.MapPost("/auth/logout", (HttpContext context) =>
{
    context.Response.Cookies.Delete("jwt_token");
    return Results.Ok(new { message = "Logout successful" });
})
.WithName("Logout")
.WithOpenApi();

// Endpoint para verificar token
app.MapGet("/auth/verify", [Authorize] (ClaimsPrincipal user) =>
{
    return Results.Ok(new { 
        message = "Token valid", 
        user = new { 
            username = user.Identity?.Name,
            email = user.FindFirst(ClaimTypes.Email)?.Value,
            userId = user.FindFirst("userid")?.Value
        }
    });
})
.WithName("VerifyToken")
.WithOpenApi();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

// PROTECCIÓN JWT: Solo usuarios autenticados pueden acceder a endpoints sensibles
// Ejemplo: Proteger endpoints de órdenes y usuarios
app.MapGet("/orders", [Authorize] async (OrderService service) =>
{
    var orders = await service.GetAllAsync();
    return Results.Ok(orders);
})
.RequireAuthorization()
.WithName("GetAllOrders").WithOpenApi();

app.MapGet("/orders/{id}", [Authorize] async (int id, OrderService service) =>
{
    var order = await service.GetByIdAsync(id);
    return order is not null ? Results.Ok(order) : Results.NotFound();
})
.RequireAuthorization()
.WithName("GetOrderById").WithOpenApi();

app.MapPost("/orders", [Authorize] async (OrderDto dto, OrderService service) =>
{
    var validator = new OrderDtoValidator();
    var validationResult = validator.Validate(dto);
    if (!validationResult.IsValid)
        return Results.ValidationProblem(validationResult.ToDictionary());
    var order = new Domain.Entities.Order
    {
        OrderDate = dto.OrderDate,
        UserId = dto.UserId,
        Items = dto.Items?.ConvertAll(i => new Domain.Entities.OrderItem
        {
            ProductId = i.ProductId,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }) ?? new List<Domain.Entities.OrderItem>()
    };
    await service.AddAsync(order);
    return Results.Created($"/orders/{order.Id}", order);
})
.RequireAuthorization()
.WithName("CreateOrder").WithOpenApi();

app.MapPut("/orders/{id}", [Authorize] async (int id, OrderDto dto, OrderService service) =>
{
    var validator = new OrderDtoValidator();
    var validationResult = validator.Validate(dto);
    if (!validationResult.IsValid)
        return Results.ValidationProblem(validationResult.ToDictionary());
    var order = await service.GetByIdAsync(id);
    if (order is null) return Results.NotFound();
    order.OrderDate = dto.OrderDate;
    order.UserId = dto.UserId;
    order.Items = dto.Items?.ConvertAll(i => new Domain.Entities.OrderItem
    {
        ProductId = i.ProductId,
        Quantity = i.Quantity,
        UnitPrice = i.UnitPrice
    }) ?? new List<Domain.Entities.OrderItem>();
    await service.UpdateAsync(order);
    return Results.Ok(order);
})
.RequireAuthorization()
.WithName("UpdateOrder").WithOpenApi();

app.MapDelete("/orders/{id}", [Authorize] async (int id, OrderService service) =>
{
    var order = await service.GetByIdAsync(id);
    if (order is null) return Results.NotFound();
    await service.DeleteAsync(id);
    return Results.NoContent();
})
.RequireAuthorization()
.WithName("DeleteOrder").WithOpenApi();
app.MapGet("/users", async (UserService service) =>
    {
        var users = await service.GetAllAsync();
        return Results.Ok(users);
    })
    .WithName("GetAllUsers").WithOpenApi();

app.MapGet("/users/{id}", async (int id, UserService service) =>
    {
        var user = await service.GetByIdAsync(id);
        return user is not null ? Results.Ok(user) : Results.NotFound();
    })
    .WithName("GetUserById").WithOpenApi();

app.MapPost("/users", async (UserDto dto, UserService service) =>
    {
        var validator = new UserDtoValidator();
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
            return Results.ValidationProblem(validationResult.ToDictionary());
        var user = new Domain.Entities.User
        {
            Username = dto.Username,
            Email = dto.Email,
            IsActive = dto.IsActive,
            PasswordHash = "" // Debe ser asignado correctamente en registro real
        };
        await service.AddAsync(user);
        return Results.Created($"/users/{user.Id}", user);
    })
    .WithName("CreateUser").WithOpenApi();

app.MapPut("/users/{id}", async (int id, UserDto dto, UserService service) =>
    {
        var validator = new UserDtoValidator();
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
            return Results.ValidationProblem(validationResult.ToDictionary());
        var user = await service.GetByIdAsync(id);
        if (user is null) return Results.NotFound();
        user.Username = dto.Username;
        user.Email = dto.Email;
        user.IsActive = dto.IsActive;
        await service.UpdateAsync(user);
        return Results.Ok(user);
    })
    .WithName("UpdateUser").WithOpenApi();

app.MapDelete("/users/{id}", async (int id, UserService service) =>
    {
        var user = await service.GetByIdAsync(id);
        if (user is null) return Results.NotFound();
        await service.DeleteAsync(id);
        return Results.NoContent();
    })
    .WithName("DeleteUser").WithOpenApi();
app.MapGet("/suppliers", async (SupplierService service) =>
    {
        var suppliers = await service.GetAllAsync();
        return Results.Ok(suppliers);
    })
    .WithName("GetAllSuppliers").WithOpenApi();

app.MapGet("/suppliers/{id}", async (int id, SupplierService service) =>
    {
        var supplier = await service.GetByIdAsync(id);
        return supplier is not null ? Results.Ok(supplier) : Results.NotFound();
    })
    .WithName("GetSupplierById").WithOpenApi();

app.MapPost("/suppliers", async (SupplierDto dto, SupplierService service) =>
    {
        var validator = new SupplierDtoValidator();
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
            return Results.ValidationProblem(validationResult.ToDictionary());
        var supplier = new Domain.Entities.Supplier
        {
            Name = dto.Name,
            ContactEmail = dto.ContactEmail,
            Phone = dto.Phone
        };
        await service.AddAsync(supplier);
        return Results.Created($"/suppliers/{supplier.Id}", supplier);
    })
    .WithName("CreateSupplier").WithOpenApi();

app.MapPut("/suppliers/{id}", async (int id, SupplierDto dto, SupplierService service) =>
    {
        var validator = new SupplierDtoValidator();
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
            return Results.ValidationProblem(validationResult.ToDictionary());
        var supplier = await service.GetByIdAsync(id);
        if (supplier is null) return Results.NotFound();
        supplier.Name = dto.Name;
        supplier.ContactEmail = dto.ContactEmail;
        supplier.Phone = dto.Phone;
        await service.UpdateAsync(supplier);
        return Results.Ok(supplier);
    })
    .WithName("UpdateSupplier").WithOpenApi();

app.MapDelete("/suppliers/{id}", async (int id, SupplierService service) =>
    {
        var supplier = await service.GetByIdAsync(id);
        if (supplier is null) return Results.NotFound();
        await service.DeleteAsync(id);
        return Results.NoContent();
    })
    .WithName("DeleteSupplier").WithOpenApi();
app.MapGet("/categories", async (CategoryService service) =>
    {
        var categories = await service.GetAllAsync();
        return Results.Ok(categories);
    })
    .WithName("GetAllCategories").WithOpenApi();

app.MapGet("/categories/{id}", async (int id, CategoryService service) =>
    {
        var category = await service.GetByIdAsync(id);
        return category is not null ? Results.Ok(category) : Results.NotFound();
    })
    .WithName("GetCategoryById").WithOpenApi();

app.MapPost("/categories", async (CategoryDto dto, CategoryService service) =>
    {
        var validator = new CategoryDtoValidator();
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
            return Results.ValidationProblem(validationResult.ToDictionary());
        var category = new Domain.Entities.Category
        {
            Name = dto.Name,
            Description = dto.Description
        };
        await service.AddAsync(category);
        return Results.Created($"/categories/{category.Id}", category);
    })
    .WithName("CreateCategory").WithOpenApi();

app.MapPut("/categories/{id}", async (int id, CategoryDto dto, CategoryService service) =>
    {
        var validator = new CategoryDtoValidator();
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
            return Results.ValidationProblem(validationResult.ToDictionary());
        var category = await service.GetByIdAsync(id);
        if (category is null) return Results.NotFound();
        category.Name = dto.Name;
        category.Description = dto.Description;
        await service.UpdateAsync(category);
        return Results.Ok(category);
    })
    .WithName("UpdateCategory").WithOpenApi();

app.MapDelete("/categories/{id}", async (int id, CategoryService service) =>
    {
        var category = await service.GetByIdAsync(id);
        if (category is null) return Results.NotFound();
        await service.DeleteAsync(id);
        return Results.NoContent();
    })
    .WithName("DeleteCategory").WithOpenApi();
app.MapGet("/products", async (ProductService service) =>
    {
        var products = await service.GetAllAsync();
        return Results.Ok(products);
    })
    .WithName("GetAllProducts").WithOpenApi();

app.MapGet("/products/{id}", async (int id, ProductService service) =>
    {
        var product = await service.GetByIdAsync(id);
        return product is not null ? Results.Ok(product) : Results.NotFound();
    })
    .WithName("GetProductById").WithOpenApi();

app.MapPost("/products", async (ProductDto dto, ProductService service) =>
{
    var validator = new ProductDtoValidator();
    var validationResult = validator.Validate(dto);
    if (!validationResult.IsValid)
        return Results.ValidationProblem(validationResult.ToDictionary());
    var product = new Domain.Entities.Product
    {
        Name = dto.Name,
        Description = dto.Description,
        Price = dto.Price,
        Stock = dto.Stock,
        CategoryId = dto.CategoryId,
        SupplierId = dto.SupplierId
    };
    await service.AddAsync(product);
    return Results.Created($"/products/{product.Id}", product);
})
.WithName("CreateProduct").WithOpenApi();

app.MapPut("/products/{id}", async (int id, ProductDto dto, ProductService service) =>
{
    var validator = new ProductDtoValidator();
    var validationResult = validator.Validate(dto);
    if (!validationResult.IsValid)
        return Results.ValidationProblem(validationResult.ToDictionary());
    var product = await service.GetByIdAsync(id);
    if (product is null) return Results.NotFound();
    product.Name = dto.Name;
    product.Description = dto.Description;
    product.Price = dto.Price;
    product.Stock = dto.Stock;
    product.CategoryId = dto.CategoryId;
    product.SupplierId = dto.SupplierId;
    await service.UpdateAsync(product);
    return Results.Ok(product);
})
.WithName("UpdateProduct").WithOpenApi();

app.MapDelete("/products/{id}", async (int id, ProductService service) =>
    {
        var product = await service.GetByIdAsync(id);
        if (product is null) return Results.NotFound();
        await service.DeleteAsync(id);
        return Results.NoContent();
    })
    .WithName("DeleteProduct").WithOpenApi();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
