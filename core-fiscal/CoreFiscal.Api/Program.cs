using Microsoft.EntityFrameworkCore; 
using CoreFiscal.Api.Data; 

var builder = WebApplication.CreateBuilder(args); 

// Add services to the container. 

builder.Services.AddControllers(); 
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle 
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen(); 

// Configure PostgreSQL 
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection"); 
builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseNpgsql(connectionString, b => b.MigrationsHistoryTable("__EFMigrationsHistory", "fiscal"))); 

var app = builder.Build(); 

// Configure the HTTP request pipeline. 
if (app.Environment.IsDevelopment()) 
{ 
    app.UseSwagger(); 
    app.UseSwaggerUI(); 
} 

// Apply migrations on startup 
using (var scope = app.Services.CreateScope()) 
{ 
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); 
    dbContext.Database.Migrate(); 
} 

app.UseAuthorization(); 

app.MapControllers(); 

app.Run();

