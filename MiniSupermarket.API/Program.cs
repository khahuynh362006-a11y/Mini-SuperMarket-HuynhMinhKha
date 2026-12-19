using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Filters;
using MiniSupermarket.API.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<BadmintonDbContext>(options => options.UseSqlServer(connectionString));

// Cùng một khóa được dùng để ký và kiểm tra JWT. Máy phát triển có thể dùng khóa tạm trong RAM.
string? jwtSecret = builder.Configuration["JwtSettings:Secret"];
byte[] signingKey;
if (string.IsNullOrWhiteSpace(jwtSecret))
{
    if (!builder.Environment.IsDevelopment())
    {
        throw new InvalidOperationException("Cần cấu hình JwtSettings__Secret ngoài môi trường Development.");
    }

    signingKey = RandomNumberGenerator.GetBytes(32);
}
else
{
    signingKey = Encoding.UTF8.GetBytes(jwtSecret);
    if (signingKey.Length < 32)
    {
        throw new InvalidOperationException("JwtSettings__Secret phải có ít nhất 32 byte UTF-8.");
    }
}

var jwtParameters = new TokenValidationParameters
{
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(signingKey),
    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
    ValidateIssuer = true,
    ValidIssuer = "BadmintonBooking",
    ValidateAudience = true,
    ValidAudience = "BadmintonBooking.API",
    ValidateLifetime = true,
    ClockSkew = TimeSpan.Zero
};

builder.Services.AddSingleton(jwtParameters);
builder.Services.AddSingleton<UserAccountStore>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = jwtParameters;
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var user = context.Principal;
                var accounts = context.HttpContext.RequestServices.GetRequiredService<UserAccountStore>();
                if (!int.TryParse(user?.FindFirstValue(ClaimTypes.NameIdentifier), out int id)
                    || !accounts.IsTokenCurrent(id, user?.FindFirstValue(ClaimTypes.Role),
                        user?.FindFirstValue(UserAccountStore.AccountVersionClaim)))
                {
                    context.Fail("Tài khoản hoặc quyền truy cập đã thay đổi.");
                }
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

// Thêm Controllers và dịch vụ Swagger Gen
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        Name = "Authorization",
        In = ParameterLocation.Header,
        Description = "Nhập Bearer theo sau bởi một dấu cách và token nhận được khi đăng nhập."
    });
    options.OperationFilter<AuthorizeOperationFilter>();
});

var app = builder.Build();

// Cấu hình sử dụng Swagger ở môi trường phát triển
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
