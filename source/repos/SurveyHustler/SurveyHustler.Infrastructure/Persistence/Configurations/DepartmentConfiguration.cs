using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable(TableNames.Departments);

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.College)
                .WithMany(x => x.Departments)
                .HasForeignKey(x => x.CollegeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
