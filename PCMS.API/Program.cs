using PCMS.Core.Models;
using PCMS.Infrastructure.Repositories;

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

var builder = WebApplication.CreateBuilder(args);

// ------------ App Settings ------------
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.Configure<FileUploadSettings>(builder.Configuration.GetSection("FileUploadSettings"));

// ------------ Session ------------
builder.Services.AddDistributedMemoryCache();
builder.Services.AddDataProtection();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ------------ Http Context ------------
builder.Services.AddHttpContextAccessor();

// ------------ CORS ------------
builder.Services.AddCors(options =>
{
    options.AddPolicy(MyAllowSpecificOrigins, policy =>
    {
        policy.WithOrigins(
                "https://www.jisexam.org",
                "https://jisexam.org",
                "https://localhost:7110" // for local testing
            )
            .WithHeaders("CollegeID", "UserID", "Content-Type", "Authorization") // allow your custom headers
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// ------------ Dependencies ------------
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<IConnectionResolver, ConnectionResolver>();

// ------------ Controllers & Swagger ------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ------------ Pipeline ------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

// CORS must be here (between UseRouting & UseAuthorization)
app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.UseSession();

app.MapControllers();

app.Run();
