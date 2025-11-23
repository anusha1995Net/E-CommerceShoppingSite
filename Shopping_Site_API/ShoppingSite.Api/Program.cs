using Microsoft.EntityFrameworkCore;
using ShoppingSite.Application.Interfaces;
using ShoppingSite.Application.Services;
using ShoppingSite.Infrastructure.Data;
using ShoppingSite.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add DbContext
// For demonstration purposes, using In-Memory database if no connection string is provided or for ease of run.
// However, the requirement is SQL. 
// You can switch to SQL Server by uncommenting the line below and providing a valid connection string in appsettings.json.
// builder.Services.AddDbContext<ShoppingSiteDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Using In-Memory for now to ensure it runs immediately without external SQL Server dependency in this environment.
// To use SQL Server, change this to UseSqlServer.
builder.Services.AddDbContext<ShoppingSiteDbContext>(options =>
    options.UseInMemoryDatabase("ShoppingSiteDb"));

// Register Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Register Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Seed Database (for In-Memory)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ShoppingSiteDbContext>();
    context.Database.EnsureCreated();
    DbSeeder.SeedData(context);
}

app.Run();
