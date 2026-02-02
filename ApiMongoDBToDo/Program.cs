using ApiMongoDBToDo.DBSettings;
using ApiMongoDBToDo.Repositories.Interface;
using ApiMongoDBToDo.Repositories.Repository;
using ApiMongoDBToDo.Services.Interface;
using ApiMongoDBToDo.Services.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowSpecificOrigin",
        builder =>
        {
            builder.WithOrigins("*")
                   .AllowAnyHeader()  // Permite qualquer cabe�alho na requisi��o
                   .AllowAnyMethod(); // Permite GET, POST, PUT, DELETE, etc.
        });
});

// Add services to the container.

builder.Services.AddControllers();

// L as configuraes do appsettings.json
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// Registra o MongoClient como Singleton (uma nica instncia para a app toda)
builder.Services.AddSingleton<IMongoClient>(s =>
    new MongoClient(s.GetRequiredService<IOptions<MongoDbSettings>>().Value.ConnectionString));

// Registra o TaskRepository para injeo de dependncia
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
// Registra o TaskService para injeo de dependncia
builder.Services.AddScoped<ITaskService, TaskService>();

// Registra o UserRepository para injeo de dependncia
builder.Services.AddScoped<IUserRepository, UserRepository>();
// Registra o UserService para injeo de dependncia
builder.Services.AddScoped<IUserService, UserService>();

var jwtKey = builder.Configuration["Jwt:Key"];
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    // Define o JWT Bearer como o esquema padrao para Autenticar e Desafiar
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

        ValidateIssuer = false,
        //ValidIssuer = jwtSettings["Issuer"],

        ValidateAudience = false,
        //ValidAudience = jwtSettings["Audience"],

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Define o esquema de seguran�a (Bearer JWT)
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT no formato: Bearer SEU_TOKEN_AQUI",
    });

    // Aplica o requisito de seguran�a globalmente (para o bot�o funcionar)
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[] {}
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowSpecificOrigin");

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();