using Grpc.Net.Client;
using Healthcare.Grpc.Shared;
using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        // Enable unencrypted HTTP/2 support for local development (if using http)
        AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

        // gRPC service addresses
        var doctorServiceUrl = "https://localhost:7300";       // HTTPS recommended
        var patientServiceUrl = "https://localhost:7056";
        var prescriptionServiceUrl = "https://localhost:7141";

        // Create channels with certificate bypass for local dev
        var httpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        using var doctorChannel = GrpcChannel.ForAddress(doctorServiceUrl, new GrpcChannelOptions { HttpHandler = httpHandler });
        using var patientChannel = GrpcChannel.ForAddress(patientServiceUrl, new GrpcChannelOptions { HttpHandler = httpHandler });
        using var prescriptionChannel = GrpcChannel.ForAddress(prescriptionServiceUrl, new GrpcChannelOptions { HttpHandler = httpHandler });

        // Create gRPC clients
        var doctorClient = new DoctorService.DoctorServiceClient(doctorChannel);
        var patientClient = new PatientService.PatientServiceClient(patientChannel);
        var prescriptionClient = new PrescriptionService.PrescriptionServiceClient(prescriptionChannel);

        try
        {
            // Call DoctorService
            var doctorResponse = await doctorClient.GetDoctorByIdAsync(new DoctorRequest { Id = 3 });

            // Call PatientService
            var patientResponse = await patientClient.GetPatientByIdAsync(new PatientRequest { Id = 1 });

            // Call PrescriptionService
            var prescriptionResponse = await prescriptionClient.GetPrescriptionByIdAsync(new PrescriptionRequest { Id = 1 });

            // Display results
            Console.WriteLine("===== Doctor =====");
            Console.WriteLine($"Name: {doctorResponse.Name}");
            Console.WriteLine($"Specialization: {doctorResponse.Specialization}");

            Console.WriteLine("\n===== Patient =====");
            Console.WriteLine($"Name: {patientResponse.Name}");
            Console.WriteLine($"Age: {patientResponse.Age}");

            Console.WriteLine("\n===== Prescription =====");
            Console.WriteLine($"PatientId: {prescriptionResponse.PatientId}");
            Console.WriteLine($"Medicine: {prescriptionResponse.Medicine}");
        }
        catch (Grpc.Core.RpcException rpcEx)
        {
            Console.WriteLine($"gRPC error: {rpcEx.Status.Detail}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
