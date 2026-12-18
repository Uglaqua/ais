using Model;
using System.Data.Entity;

namespace DataLayer
{
    public class StepDbContext : DbContext
    {
        public StepDbContext() : base("name=StepCounter")
        {
        }

        public DbSet<StepRecord> StepRecords { get; set; }
    }
}
