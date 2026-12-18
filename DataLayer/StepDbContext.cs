using Model;
using System.Data.Entity;

namespace DataLayer
{
    public class StepDbContext : DbContext
    {
        public StepDbContext() : base("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\sterr\\Desktop\\StepCounter (7)\\StepCounter\\DataLayer\\Database1.mdf\";Integrated Security=True") { }
        public DbSet<StepRecord> StepRecord { get; set; }
    }
}