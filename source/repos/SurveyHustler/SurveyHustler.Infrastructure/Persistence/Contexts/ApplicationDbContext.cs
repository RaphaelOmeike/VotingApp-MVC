using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SurveyHustler.Domain.Entities;
using System.Reflection.Emit;

namespace SurveyHustler.Infrastructure.Persistence.Contexts
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        //public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
        public DbSet<AccountDetail> AccountDetails => Set<AccountDetail>();
        public DbSet<College> Colleges => Set<College>();
        public DbSet<Condition> Conditions => Set<Condition>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Lecturer> Lecturers => Set<Lecturer>();
        public DbSet<Person> Persons => Set<Person>();
        public DbSet<PersonSurvey> PersonSurveys => Set<PersonSurvey>();
        public DbSet<Postgrad> Postgrads => Set<Postgrad>();
        public DbSet<Session> Sessions => Set<Session>();
        public DbSet<School> Schools => Set<School>();
        public DbSet<Survey> Surveys => Set<Survey>();
        public DbSet<Transaction> Transactions => Set<Transaction>();   
        public DbSet<Wallet> Wallets => Set<Wallet>();


        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(builder);
            builder.HasDefaultSchema("SurveyHustler");
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable(name: "Users");
            });
            builder.Entity<IdentityRole>(entity =>
            {
                entity.ToTable(name: "Roles");
            });
            builder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("UserRoles");
            });
            builder.Entity<IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("UserClaims");
            });
            builder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("UserLogins");
            });
            builder.Entity<IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("RoleClaims");
            });
            builder.Entity<IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("UserTokens");
            });
        }

    }
}
