using Microsoft.EntityFrameworkCore;
using Technical_Assessment.Models;

namespace Technical_Assessment.Data
{
    // Ensure ApplicationDbContext inherits from Microsoft.EntityFrameworkCore.DbContext
    public class ApplicationDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<Manager> Managers { get; set; }

     

        public DbSet<TaskDetailed> TaskDetaileds { get; set; }
    }
}