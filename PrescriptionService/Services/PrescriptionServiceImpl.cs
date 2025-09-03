using Grpc.Core;
using Healthcare.Grpc.Shared;

namespace PrescriptionService.Services
{
    public class PrescriptionServiceImpl : Healthcare.Grpc.Shared.PrescriptionService.PrescriptionServiceBase
    {
        public override Task<Prescription> GetPrescriptionById(PrescriptionRequest request, ServerCallContext context)
        {
            var prescription = new Prescription
            {
                Id = request.Id,
                PatientId = 1,
                DoctorId = 2,
                Medicine = "Amoxicillin 500mg"
            };

            return Task.FromResult(prescription);
        }
    }
}
