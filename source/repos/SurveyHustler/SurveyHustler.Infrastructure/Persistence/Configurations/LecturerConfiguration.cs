using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class LecturerConfiguration : IEntityTypeConfiguration<Lecturer>
    {
        public void Configure(EntityTypeBuilder<Lecturer> builder)
        {
            builder.ToTable(TableNames.Lecturers);

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Person)
                .WithOne(x => x.Lecturer)
                .HasForeignKey<Lecturer>(x => x.PersonId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Department)
               .WithMany(x => x.Lecturers)
               .HasForeignKey(x => x.DepartmentId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.School)
                .WithMany(x => x.Lecturers)
                .HasForeignKey(x => x.SchoolId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
