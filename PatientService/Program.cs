using PatientService.Services;
using Grpc.Reflection;
using Grpc.Reflection.V1Alpha;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// Add gRPC services
builder.Services.AddGrpc();
builder.Services.AddGrpcReflection(); // <-- enable reflection

// Configure Kestrel to use HTTP/2 with HTTPS
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(7056, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2; // MUST use HTTP/2
        listenOptions.UseHttps(); // MUST use HTTPS for gRPC
    });
});

var app = builder.Build();

// Map gRPC service
app.MapGrpcService<PatientServiceImpl>();

// Enable reflection only in Development
if (app.Environment.IsDevelopment())
{
    app.MapGrpcReflectionService(); // <-- expose reflection endpoint
}

// Optional: basic HTTP endpoint
app.MapGet("/", () => "PatientService running...");

app.Run();
