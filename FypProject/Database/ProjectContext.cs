using System.Reflection;
using FypProject.Database.Tables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FypProject.Database
{
    public class ProjectContext : DbContext
    {
        public ProjectContext(DbContextOptions<ProjectContext> options)
        : base(options)
        { }

        public virtual DbSet<User> tblusers { get; set; }
        public virtual DbSet<Role> tblroles { get; set; }
        public virtual DbSet<Devices> tbldevicesSetup { get; set; }
        public virtual DbSet<BuildingArea> tblbuildingAreasSetup { get; set; }
        public virtual DbSet<Verification> tblverfications { get; set; }
        public virtual DbSet<Protocol> tblprotocols { get; set; }
        public virtual DbSet<EmployeeLogging> tblemployeeLogging { get; set; }
        public virtual DbSet<EmployeeTracking> tblemployeeTracking { get; set; }
        public virtual DbSet<FireLocation> tblfirelocation { get; set; }
        public virtual DbSet<Notifications> tblnotifications { get; set; }
        public virtual DbSet<AuditReports> tblauditreports { get; set; }
        public virtual DbSet<Admin> tbladministrator { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }

    public class ProjectContextFactory : IDesignTimeDbContextFactory<ProjectContext>
    {
        public ProjectContext CreateDbContext(string[] args)
        {
            // Build configuration
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            // Get connection string
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // Configure DbContext
            var optionsBuilder = new DbContextOptionsBuilder<ProjectContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new ProjectContext(optionsBuilder.Options);
        }
    }
}
