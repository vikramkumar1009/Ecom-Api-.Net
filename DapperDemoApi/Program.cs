using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Data;
using Npgsql;
using DapperDemoApi.Services;
using DapperDemoInterface.LoginInterface;
using DapperDemoRepository.LoginRepo;
using DapperDemoInterface.UserInterface;
using DapperDemoRepository.UserRepo;
using DapperDemoInterface.Categories;
using DapperDemoRepository.CategoryRepo;
using DapperDemoInterface.Product;
using DapperDemoRepository.ProductRepo;
using DapperDemoInterface.CartInterface;
using DapperDemoRepository.CarRepo;
using DapperDemoInterface.ExcelImport;
using DapperDemoRepository.ExcelImport;
using DapperDemoApi.Services.ExcelImport;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "DapperDemo", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter JWT token like: Bearer {your token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


builder.Services.AddScoped<IDbConnection>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return new NpgsqlConnection(config.GetConnectionString("DefaultConnection"));
});


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

builder.Services.AddAuthorization();


builder.Services.AddScoped<Iuser, UserRepo>();
builder.Services.AddScoped<Ilogin, LoginRepo>();
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<Icategory, CatRepo>();
builder.Services.AddScoped<Iproduct, ProductRepo>();
builder.Services.AddScoped<ICart, CartRepo>();
builder.Services.AddScoped<IexcelImport, EmployeeRepository>();
builder.Services.AddScoped<ExcelService>();
builder.Services.AddScoped<EmployeeExportService>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
