using DoctorService.Data;
using DoctorService.Services;
using Microsoft.EntityFrameworkCore;
using Grpc.Reflection;
using Grpc.Reflection.V1Alpha;

var builder = WebApplication.CreateBuilder(args);

// Add EF Core
builder.Services.AddDbContext<DoctorDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add gRPC
builder.Services.AddGrpc();
builder.Services.AddGrpcReflection(); // Reflection for clients like Postman/grpcurl

var app = builder.Build();

// Map gRPC service
app.MapGrpcService<DoctorServiceImpl>();

// Enable reflection only in Development
if (app.Environment.IsDevelopment())
{
    app.MapGrpcReflectionService();
}

// Optional: simple GET endpoint for health check
app.MapGet("/", () => "DoctorService running...");

app.Run();
