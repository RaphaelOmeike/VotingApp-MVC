using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class UndergradConfiguration : IEntityTypeConfiguration<Undergrad>
    {
        public void Configure(EntityTypeBuilder<Undergrad> builder)
        {
            builder.ToTable(TableNames.Undergrads);

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Person)
                .WithOne(x => x.Undergrad)
                .HasForeignKey<Undergrad>(x => x.PersonId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Course)
                .WithMany(x => x.Undergrads)
                .HasForeignKey(x => x.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.School)
                .WithMany(x => x.Undergrads)
                .HasForeignKey(x => x.SchoolId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
