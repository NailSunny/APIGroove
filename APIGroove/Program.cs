using APIGroove.DataBaseContext;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using APIGroove.Interfaces;
using APIGroove.Service;
using Microsoft.OpenApi.Models;
using APIGroove;
using APIGroove.Helpers;
using APIGroove.Interfaces.SMS;
using APIGroove.Service.SMS_service;
using StackExchange.Redis;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddScoped<IUserAbonementService, UserAbonementService>();
builder.Services.AddScoped<ITrialAbonementService, TrialAbonementService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();
builder.Services.AddScoped<IVisitLogService, VisitLogService>();
builder.Services.AddScoped<IAbonementService, AbonementService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IConfirmPurchaseService, ConfirmPurchaseService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<IRegistryGroupService, RegistryGroupService>();
builder.Services.AddScoped<IPersonalTrainingService, PersonalTrainingService>();
builder.Services.AddScoped<IArendaService, ArendaService>();
builder.Services.AddScoped<IHallRentalService, HallRentalService>();
builder.Services.AddScoped<IRegistryService, RegistryService>();
builder.Services.AddScoped<IArendaListService, ArendaListService>();
builder.Services.AddHttpClient<ISmsService, TextbeltSmsService>();
builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPasswordEmailResetService, PasswordResetEmailService>();
builder.Services.AddScoped<IBalanceService, BalanceService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IHallService, HallService>();
builder.Services.AddScoped<ITypeClassService, TypeClassService>();
builder.Services.AddScoped<IAdminScheduleService, AdminScheduleService>();
builder.Services.AddScoped<IScheduleDraftService, ScheduleDraftService>();
builder.Services.AddScoped<IAdminScheduleWeekService, AdminScheduleWeekService>();
builder.Services.AddScoped<INewsBannerService, NewsBannerService>();
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
builder.Services.AddScoped<IReportsService, ReportsService>();

builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TestDbString")), ServiceLifetime.Scoped);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "APIGroove", Version = "v1" });

    // ????????? ???????? ??? UploadPhoto
    c.OperationFilter<FileUploadOperationFilter>();
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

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
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
        ctx.Context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, OPTIONS");
    }
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseCors("AllowAll");

//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
