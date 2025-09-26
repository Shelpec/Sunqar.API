// --- File: Sunqar.Api/Program.cs ---
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Sunqar.Core.Entities;
using Sunqar.Infrastructure.Data;
using System.Text.Json.Serialization;
using Sunqar.Core.Interfaces;
using Sunqar.Core.Mappers;
using Sunqar.Core.Services;
using Sunqar.Infrastructure.Repositories;
using Sunqar.Api.Services;
using Sunqar.Infrastructure.ExternalServices; // <-- ДОБАВИТЬ

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;


// 1. КОНФИГУРАЦИЯ БАЗЫ ДАННЫХ И IDENTITY
// ----------------------------------------------------
var connectionString = configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    // Настройки пароля (можно сделать строже для production)
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


// 2. НАСТРОЙКА JWT АУТЕНТИФИКАЦИИ
// ----------------------------------------------------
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
        ValidIssuer = configuration["Jwt:Issuer"],
        ValidAudience = configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]))
    };
});


// 3. РЕГИСТРАЦИЯ СЕРВИСОВ В DI-КОНТЕЙНЕРЕ

// Регистрируем сервисы и репозитории
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ILessonService, LessonService>(); // <-- ДОБАВЛЕНО
// Регистрируем AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Services.AddScoped<ITokenService, TokenService>(); // <-- ДОБАВЛЕНО
builder.Services.AddScoped<IAiTaskPromptService, AiTaskPromptService>(); // <-- ДОБАВЛЕНО
// --- "ПЕРЕКЛЮЧАТЕЛЬ" AI ---
// Старая регистрация OpenAI:
// builder.Services.AddScoped<IAiAssistantService, OpenAiAssistantService>();

// Новая регистрация Google Gemini Pro:
builder.Services.AddScoped<IAiAssistantService, GoogleAiAssistantService>(); // <-- ВОТ И ВСЕ!

// Регистрация нашего сидера
builder.Services.AddScoped<DataSeeder>();

// ----------------------------------------------------
// TODO: Зарегистрировать репозитории и сервисы из Core и Infrastructure
// builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
// builder.Services.AddScoped<ICourseService, CourseService>();
// builder.Services.AddScoped<IProgressService, ProgressService>();
// builder.Services.AddScoped<IExperienceService, ExperienceService>();
// builder.Services.AddScoped<IAiAssistantService, OpenAiAssistantService>();
// builder.Services.AddScoped<ITokenService, TokenService>(); // Сервис для генерации JWT

// TODO: Настроить AutoMapper
// builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);


// 4. НАСТРОЙКА КОНТРОЛЛЕРОВ И API
// ----------------------------------------------------
builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Игнорируем циклические ссылки при сериализации в JSON
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

builder.Services.AddEndpointsApiExplorer();


// 5. НАСТРОЙКА SWAGGER ДЛЯ РАБОТЫ С JWT
// ----------------------------------------------------
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Sunqar API", Version = "v1" });

    // Добавляем кнопку "Authorize" в Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid JWT token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });

    // Указываем, что эндпоинты могут требовать этот security scheme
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
            new string[]{}
        }
    });
});


//// 6. НАСТРОЙКА CORS
//// ----------------------------------------------------
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowFrontend", policy =>
//    {
//        policy.WithOrigins(configuration["Cors:AllowedOrigin"])
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});

// ======================================================================================
// СБОРКА ПРИЛОЖЕНИЯ
// ======================================================================================
var app = builder.Build();

// ЗАПУСК СИДЕРА ПРИ СТАРТЕ ПРИЛОЖЕНИЯ (только один раз)
// Это гарантирует, что у нас всегда будут нужные роли в базе данных
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var seeder = services.GetRequiredService<DataSeeder>();
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during database seeding.");
    }
}


// ======================================================================================
// КОНВЕЙЕР ОБРАБОТКИ HTTP-ЗАПРОСОВ (MIDDLEWARE PIPELINE)
// ПОРЯДОК ЗДЕСЬ КРИТИЧЕСКИ ВАЖЕН!
// ======================================================================================

// В режиме разработки включаем Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Sunqar API v1");
        // Делаем Swagger UI главной страницей для удобства разработки
        options.RoutePrefix = string.Empty;
    });
}

// Перенаправляем HTTP запросы на HTTPS
app.UseHttpsRedirection();

// Включаем CORS. Обязательно до Authentication/Authorization!
app.UseCors("AllowFrontend");

// Включаем аутентификацию (проверяет, кто ты)
app.UseAuthentication();

// Включаем авторизацию (проверяет, что тебе можно делать)
app.UseAuthorization();

// Подключаем эндпоинты контроллеров
app.MapControllers();

// Запускаем приложение
app.Run();