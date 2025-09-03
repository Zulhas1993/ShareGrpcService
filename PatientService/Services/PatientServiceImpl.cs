using Grpc.Core;
using Healthcare.Grpc.Shared;

namespace PatientService.Services
{
    public class PatientServiceImpl : Healthcare.Grpc.Shared.PatientService.PatientServiceBase
    {
        public override Task<Patient> GetPatientById(PatientRequest request, ServerCallContext context)
        {
            var patient = new Patient
            {
                Id = request.Id,
                Name = "John Doe",
                Age = 30
            };

            return Task.FromResult(patient);
        }
    }
}
