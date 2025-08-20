var builder = WebApplication.CreateBuilder(args);

// ? Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();          // Required for session storage
builder.Services.AddDataProtection();                  // Required for session encryption
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);    // Customize as needed
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLMS", builder =>
    {
        builder.WithOrigins("https://localhost:7110/")
               .AllowAnyHeader()
               .AllowAnyMethod()
               .AllowCredentials();
    });
});


var app = builder.Build();

// ? Add session middleware BEFORE routing
app.UseSession();

app.UseCors("AllowLMS");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}



app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SubjectMaster}/{action=SubjectDetails}/{id?}");

app.Run();
