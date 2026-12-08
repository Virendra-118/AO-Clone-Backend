using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MongoDB.Driver;
using System.Text;
using Tax___Accounts_Module_Clone_Implementation.Models;
using Tax___Accounts_Module_Clone_Implementation.Services;
using Tax___Accounts_Module_Clone_Implementation.Settings;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Configure JWT Bearer authentication
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    // Configure security requirement
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] =
                new List<string>()
        });
});


builder.Services.AddSingleton<MongoDbContext>();

//builder.Services.AddSingleton<IMongoClient>(sp =>
//{
//    var configuration = sp.GetRequiredService<IConfiguration>();

//    var connectionString =
//        configuration["MongoDB:ConnectionString"];

//    return new MongoClient(connectionString);
//});

//builder.Services.AddSingleton(sp =>
//{
//    var configuration = sp.GetRequiredService<IConfiguration>();

//    var client = sp.GetRequiredService<IMongoClient>();

//    var databaseName =
//        configuration["MongoDB:DatabaseName"];

//    var collectionName =
//        configuration["MongoDB:CollectionName"];

//    var database = client.GetDatabase(databaseName);

//    return database.GetCollection<ActingOfficeUsers>(collectionName);
//});

// Configure JWT settings
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings")
);

// Configure JWT Authentication
var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>();

if (jwtSettings == null ||
    string.IsNullOrWhiteSpace(jwtSettings.SecretKey) || string.IsNullOrWhiteSpace(jwtSettings.Issuer) || string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
    jwtSettings.ExpiryInMinutes <= 0)
{
    throw new InvalidOperationException(
        "JWT configuration is missing or invalid."
    );
}

var key = Convert.FromBase64String(jwtSettings.SecretKey);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })

.AddJwtBearer(options =>
{
    options.MapInboundClaims = false;

    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey =
                new SymmetricSecurityKey(key),

            ValidateLifetime = true,

            RoleClaimType = "role"
        };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine(context.Exception);
            return Task.CompletedTask;
        }
    };
});


// Configure Authorization
builder.Services.AddAuthorization();

// configure CORD Policy

builder.Services.AddCors(options =>
{
    options.AddPolicy("Tax and Accounts Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();

app.UseCors("Tax and Accounts Frontend");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
