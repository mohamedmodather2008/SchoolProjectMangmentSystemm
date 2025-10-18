using Microsoft.EntityFrameworkCore;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;
using SchoolProjectMangmentSystemm.Repo;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContxt>(c => c.UseSqlServer(builder.Configuration.GetConnectionString("conn")));
builder.Services.AddScoped(typeof(IGenric<>), typeof(GenricRepo<>));
builder.Services.AddScoped<IStudent, StudentRepo>();
builder.Services.AddScoped<ITeacher, TeacherRepo>();
builder.Services.AddScoped<IClass, ClassRepo>();
builder.Services.AddScoped<ISubject, SubjectRepo>();
builder.Services.AddScoped<IStudentProfile, StudentprofileRepo>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
