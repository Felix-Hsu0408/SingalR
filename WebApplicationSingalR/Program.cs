using WebApplicationSingalR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// 加入 SignalR
builder.Services.AddSignalR();
//builder.Services.AddAuthentication("Cookies")
//     .AddCookie("Cookies", options =>
//     {
//         options.LoginPath = "/Login";
//     });
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // 必須在 UseAuthorization 之前
app.UseAuthorization();

app.MapRazorPages();

// 設定 Hub 路由
app.MapHub<ChatHub>("/chatHub");

app.Run();
