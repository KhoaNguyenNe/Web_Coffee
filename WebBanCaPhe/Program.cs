using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using WebBanCaPhe.Data;
using WebBanCaPhe.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Cấu hình Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

//Đăng ký DbContext
builder.Services.AddDbContext<QlbanCaPheContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("QLBHCF"));
});

//Đăng ký Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/DangNhap/Index";
    //Đăng nhập rồi mà ko có quyền  thì sẽ chuyển vào trang
    options.AccessDeniedPath = "/KhongCoQuyen";
});

//Đăng ký VNPay
builder.Services.AddSingleton<IVNPayService, VNPayService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Thêm Session middleware
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

//Đăng ký Area Admin
app.MapControllerRoute(
    name: "areas_admin",
    pattern: "Admin/{controller=Home}/{action=Index}/{id?}",
    defaults: new { area = "Admin" }
);

app.MapControllerRoute(
    name: "areas",
    pattern: "NhanVienGiaoHang/{controller=Home}/{action=Index}/{id?}",
    defaults: new { area = "NhanVienGiaoHang" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
