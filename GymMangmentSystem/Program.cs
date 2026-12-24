using AutoMapper;
using GymManagementSystemGroup03;
using GymMangmentSystem;
using GymMangmentSystem.Repsatories.Classes;
using GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.Services.Classes;
using GymMangmentSystem.Services.Implementations;
using GymMangmentSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using GymMangmentSystem.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IPlaneRepository , PlanRepositry>();
builder.Services.AddScoped<IPlaneServices,PlanServices>();
builder.Services.AddScoped<IMemberRepository, MemberRepositry>();
builder.Services.AddScoped<IMemberServices,MemberServices>();
builder.Services.AddAutoMapper(mapper =>
{
    mapper.AddProfile(new MappingProfile());
}
);
builder.Services.AddDbContext<GymDbContext>
    

    
    (
    options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("Default Connection"));
    }
    );
builder.Services.AddScoped<ITrainerService, TrainerService>();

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
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
