using Microsoft.EntityFrameworkCore;
using MLG_TEST.Data;
using MLG_TEST.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<IReqresClient, ReqresClient>(client =>
{
    var reqres = builder.Configuration.GetSection("Reqres");

    // The trailing slash keeps "/api" when relative URLs are appended.
    client.BaseAddress = new Uri(reqres["BaseUrl"]!.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromMilliseconds(reqres.GetValue<int>("Timeout"));
    client.DefaultRequestHeaders.Add("x-api-key", reqres["ApiKey"]);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "Employees",
    pattern: "Employees/{action=Index}/{id?}",
    defaults: new { controller = "Employees" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
