using Microsoft.EntityFrameworkCore;
using Test.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Test.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//Cấu hình kết nối đến SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Đăng ký dịch vụ cho NhanVienController
builder.Services.AddControllers();

//Đăng ký dịch vụ Swagger/OpenAPI
builder.Services.AddSwaggerGen();

//Đăng ký dịch vụ FakeUserService
builder.Services.AddSingleton<FakeUserService>();
// Cấu hình xác thực bằng cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login"; // Đường dẫn đến trang đăng nhập
        options.AccessDeniedPath = "/access-denied"; // Đường dẫn đến trang từ chối truy cập
    });

// Cấu hình phân quyền
builder.Services.AddAuthorization(options =>
{
    // Thêm các chính sách phân quyền nếu cần
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("UserOnly", policy => policy.RequireRole("User"));
});

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
// Enable middleware to serve generated Swagger as a JSON endpoint and the Swagger UI.
app.UseSwagger();
app.UseSwaggerUI();
// Cấu hình cho Controller
app.MapControllers();

// Cấu hình xác thực và phân quyền (phải đúng thứ tự)
app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();

app.Run();

