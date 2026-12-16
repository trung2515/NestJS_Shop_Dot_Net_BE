using Microsoft.EntityFrameworkCore;
using ShopNest.API.Data;
using ShopNest.API.Mappings;
using ShopNest.API.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ShopNestDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ShopNestConnectionString"))
           .UseSnakeCaseNamingConvention());
builder.Services.AddScoped<ICategoryRepository, SQLCategoryRepository>();
builder.Services.AddScoped<IProductRepository, SQLProductRepository>();
builder.Services.AddAutoMapper(config =>
{
    config.AddProfile<AutoMapperProfiles>();
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4000").AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
