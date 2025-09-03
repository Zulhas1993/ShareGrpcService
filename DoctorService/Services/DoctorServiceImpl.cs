using DoctorService.Data;
using Grpc.Core;
using Healthcare.Grpc.Shared;

namespace DoctorService.Services
{
    public class DoctorServiceImpl : Healthcare.Grpc.Shared.DoctorService.DoctorServiceBase
    {
        private readonly DoctorDbContext _context;

        public DoctorServiceImpl(DoctorDbContext context)
        {
            _context = context;
        }

        public override async Task<Doctor> GetDoctorById(DoctorRequest request, ServerCallContext context)
        {
            try
            {
                Console.WriteLine($"[gRPC] Fetching doctor with ID = {request.Id}");

                var doctor = await _context.Doctors.FindAsync(request.Id);

                if (doctor == null)
                {
                    Console.WriteLine($"[gRPC] Doctor {request.Id} not found in DB");
                    throw new RpcException(new Status(StatusCode.NotFound, $"Doctor {request.Id} not found."));
                }

                Console.WriteLine($"[gRPC] Found doctor: {doctor.Name}, {doctor.Specialization}");

                return new Doctor
                {
                    Id = doctor.Id,
                    Name = doctor.Name,
                    Specialization = doctor.Specialization
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[gRPC ERROR] {ex}");
                throw new RpcException(new Status(StatusCode.Internal, $"Server error: {ex.Message}"));
            }
        }
    }
}
