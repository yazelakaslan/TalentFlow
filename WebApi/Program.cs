using Business.Abstract;
using Business.Concrete;
using DataAccess.Abstract;
using DataAccess.EntityFramework;
using WebAPI.Mapping;

var builder = WebApplication.CreateBuilder(args);

// 1. Servisleri (API ve Swagger) ekle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. AutoMapper Ayarý
builder.Services.AddAutoMapper(typeof(AutoMapperConfig));

// 3. CORS Yapýlandýrmasý (Frontend eriþimi için)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowUI", policy =>
    {
        policy.WithOrigins(
                "https://localhost:7205",
                "http://localhost:5000",
                "http://localhost:3000"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// 4. Dependency Injection (Hatalarý bitiren baðlantýlar)
builder.Services.AddScoped<IApplicantService, ApplicantManager>();
builder.Services.AddScoped<IApplicantDal, EfApplicantDal>();
builder.Services.AddScoped<IJobPostingService, JobPostingManager>();
builder.Services.AddScoped<IJobPostingDal, EfJobPostingDal>();

var app = builder.Build();

// 5. Pipeline Ayarlarý
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS Middleware'i - Authorization'dan ÖNCE olmalý!
app.UseCors("AllowUI");

app.UseAuthorization();

app.MapControllers();

app.Run();