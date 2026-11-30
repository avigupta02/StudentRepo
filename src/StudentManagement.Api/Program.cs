using StudentManagement.Business;
using StudentManagement.DataAccess;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<IStudentRepository, JsonStudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();
var app = builder.Build();
app.MapControllers();
app.Run();
public partial class Program { }
