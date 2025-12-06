using SIMS.Core.Entities;
using SIMS.Core.Interfaces;
using SIMS.Infrastructure.Repositories;
using SIMS.Services.Interfaces;
using SIMS.Services.Services; // <--- QUAN TRỌNG: Để tìm thấy StudentService
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// 1. Thêm dịch vụ MVC & Razor Pages
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Cấu hình Session (Để đăng nhập)
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});
builder.Services.AddHttpContextAccessor();

// 3. ĐĂNG KÝ REPOSITORY (DÙNG CSV)
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

builder.Services.AddScoped<IRepository<Course>>(provider =>
    new CsvRepository<Course>("courses.csv"));

// --- FIX LỖI TRÙNG TÊN: CHỈ ĐỊNH RÕ NAMESPACE ---
builder.Services.AddScoped<IRepository<SIMS.Core.Entities.Enrollment>>(provider => 
    new CsvRepository<SIMS.Core.Entities.Enrollment>("enrollments.csv"));
// -------------------------------------------------

builder.Services.AddScoped<IRepository<Faculty>>(provider =>
    new CsvRepository<Faculty>("faculties.csv"));

builder.Services.AddScoped<IRepository<Admin>>(provider =>
    new CsvRepository<Admin>("admins.csv"));
builder.Services.AddScoped<IRepository<SIMS.Core.Entities.Class>>(provider =>
    new CsvRepository<SIMS.Core.Entities.Class>("classes.csv"));
builder.Services.AddScoped<IRepository<SIMS.Core.Entities.Room>>(provider =>
    new CsvRepository<SIMS.Core.Entities.Room>("rooms.csv"));
builder.Services.AddScoped<IRepository<SIMS.Core.Entities.FacultyAdmin>>(provider =>
    new CsvRepository<SIMS.Core.Entities.FacultyAdmin>("faculty_admins.csv"));
// ... (Các phần trên giữ nguyên)

// 4. ĐĂNG KÝ SERVICES (Dùng Full Namespace để tránh lỗi trùng)
// Đăng ký SERVICES (Dòng 49)
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<SIMS.Services.Interfaces.ICourseService, SIMS.Services.Services.CourseService>();
builder.Services.AddScoped<SIMS.Services.Interfaces.IEnrollmentService, SIMS.Services.Services.EnrollmentService>();
builder.Services.AddScoped<SIMS.Services.Interfaces.IFacultyService, SIMS.Services.Services.FacultyService>();
builder.Services.AddScoped<SIMS.Services.Interfaces.ICsvImportService, SIMS.Services.Services.CsvImportService>();
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IRoomService, SIMS.Services.Services.RoomService>();
// ... (Các phần dưới giữ nguyên)

var app = builder.Build();

// 5. Cấu hình Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession(); // Kích hoạt Session
app.UseAuthorization();

// Chuyển hướng trang chủ
app.MapGet("/", async context => {
    context.Response.Redirect("/Login");
    await Task.CompletedTask;
});

app.MapRazorPages();
app.MapControllers();

app.Run();