using AuthProject.Features.Auth.Register;
using AuthProject.Features.Common.Entities;
using AuthProject.Features.Common.Interfaces;
using AuthProject.Features.Common.Services;
using AuthProject.Features.Common.Settings;
using AuthProject.Features.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>() // <-- مهم جدًا
    .AddDefaultTokenProviders();

// JWT Service Configuration
builder.Services.AddScoped<IJwtService, JwtService>();
// Email Service Configuration

// EmailSettimgs Configuration
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
// MediatR Configuration
builder.Services.AddMediatR(config=>config.RegisterServicesFromAssembly(typeof(Program).Assembly));
// Or you can use the following line if you prefer to specify a handler type
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<RegisterCommandHandler>());




builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
