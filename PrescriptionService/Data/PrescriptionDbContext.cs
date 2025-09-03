using Microsoft.EntityFrameworkCore;

namespace PrescriptionService.Data
{
    public class PrescriptionDbContext : DbContext
    {
        public PrescriptionDbContext(DbContextOptions<PrescriptionDbContext> options)
            : base(options)
        {
        }

        public DbSet<PrescriptionEntity> Prescriptions { get; set; }
    }

    public class PrescriptionEntity
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string Medicine { get; set; }
    }
}
