using Microsoft.EntityFrameworkCore;
using MovieManagement_Api.Models;
using MovieManagement_Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddControllers(); 

builder.Services.AddDbContext<MovieDBContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MovieDBConnection")
    ));

// Register Services
builder.Services.AddScoped<IMovieService, MovieService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger configuration
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();

app.Run();