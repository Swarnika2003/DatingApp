using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<DatingAppDBContext>(opt =>
{
    opt.UseSqlServer(connectionString);
});

builder.Services.AddCors();

// Define CORS policy
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowAngularDev",
//         policy => policy
//             .WithOrigins("https://localhost:4200") // <-- Angular URL
//             .AllowAnyHeader()
//             .AllowAnyMethod()
//     );
// });

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("https://localhost:4200"));

// Use CORS BEFORE mapping controllers
// app.UseCors("AllowAngularDev");

app.MapControllers();


app.Run();



