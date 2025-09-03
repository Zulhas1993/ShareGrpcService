using Grpc.Net.Client;
using Healthcare.Grpc.Shared;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        // Enable unencrypted HTTP/2 support for local development (if using http)
        AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

        // gRPC service addresses
        var doctorServiceUrl = "https://localhost:7300";
        var patientServiceUrl = "https://localhost:7056";
        var prescriptionServiceUrl = "https://localhost:7141";

        // Create channels
        using var doctorChannel = GrpcChannel.ForAddress(doctorServiceUrl);
        using var patientChannel = GrpcChannel.ForAddress(patientServiceUrl);
        using var prescriptionChannel = GrpcChannel.ForAddress(prescriptionServiceUrl);

        // Create gRPC clients
        var doctorClient = new DoctorService.DoctorServiceClient(doctorChannel);
        var patientClient = new PatientService.PatientServiceClient(patientChannel);
        var prescriptionClient = new PrescriptionService.PrescriptionServiceClient(prescriptionChannel);

        try
        {
            // Call DoctorService
            var doctorRequest = new DoctorRequest { Id = 1 };
            var doctorResponse = await doctorClient.GetDoctorByIdAsync(doctorRequest);

            // Call PatientService
            var patientRequest = new PatientRequest { Id = 1 };
            var patientResponse = await patientClient.GetPatientByIdAsync(patientRequest);

            // Call PrescriptionService
            var prescriptionRequest = new PrescriptionRequest { Id = 1 };
            var prescriptionResponse = await prescriptionClient.GetPrescriptionByIdAsync(prescriptionRequest);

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
