using Grpc.Core;
using Healthcare.Grpc.Shared;

namespace DoctorService.Services
{
    public class DoctorServiceImpl : Healthcare.Grpc.Shared.DoctorService.DoctorServiceBase
    {
        public override Task<Doctor> GetDoctorById(DoctorRequest request, ServerCallContext context)
        {
            var doctor = new Doctor
            {
                Id = request.Id,
                Name = "Dr. Smith",
                Specialization = "Cardiology"
            };

            return Task.FromResult(doctor);
        }
    }
}
