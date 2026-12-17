using Microsoft.EntityFrameworkCore;
using ShopNest.API.Data;
using ShopNest.API.Mappings;
using ShopNest.API.Middlewares;
using ShopNest.API.Repositories;
using ShopNest.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(o => o.SuppressModelStateInvalidFilter = true);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ShopNestDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ShopNestConnectionString"))
           .UseSnakeCaseNamingConvention());
builder.Services.AddScoped<ICategoryRepository, SQLCategoryRepository>();
builder.Services.AddScoped<IProductRepository, SQLProductRepository>();
builder.Services.AddTransient<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddScoped<IUserRepository, SQLUserRepository>();
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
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
app.UseMiddleware<ExceptionHandlerMiddleware>();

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
