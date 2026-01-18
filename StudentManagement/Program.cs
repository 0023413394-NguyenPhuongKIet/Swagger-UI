using StudentManagement.Repositories;
using StudentManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Thêm Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Thêm CORS để cho phép HTML gọi API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

// Đăng ký Dependency Injection
// Repositories - Singleton vì dùng static list để lưu data
builder.Services.AddSingleton<IClassRepository, ClassRepository>();
builder.Services.AddSingleton<IStudentRepository, StudentRepository>();

// Services
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// Thêm Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable CORS
app.UseCors("AllowAll");

// Thiết lập trang mặc định
app.UseDefaultFiles();

// Phục vụ static files (HTML, CSS, JS)
app.UseStaticFiles();

// app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();