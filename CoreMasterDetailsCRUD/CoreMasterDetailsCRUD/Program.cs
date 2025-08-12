using CoreMasterDetailsCRUD.Contracts;
using CoreMasterDetailsCRUD.Models;
using CoreMasterDetailsCRUD.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CoreMasterDetailFahimDbContext>(op => op.UseSqlServer(builder.Configuration.GetConnectionString("con"))); //ei tuku porjonto service//Configure Service - eta optional.
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
var app = builder.Build();
app.UseStaticFiles(); // bootstrap/jquery/images egular jonno;
app.UseRouting();
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{ controller = Home}/{action=Index}/{id?}");
////app.MapGet("/", () => "Hello World!");
///
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
