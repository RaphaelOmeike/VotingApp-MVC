using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class PostgradConfiguration : IEntityTypeConfiguration<Postgrad>
    {
        public void Configure(EntityTypeBuilder<Postgrad> builder)
        {
            builder.ToTable(TableNames.Postgrads);

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Person)
                .WithOne(x => x.Postgrad)
                .HasForeignKey<Postgrad>(x => x.PersonId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Course)
                .WithMany(x => x.Postgrads)
                .HasForeignKey(x => x.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.School)
                .WithMany(x => x.Postgrad)
                .HasForeignKey(x => x.SchoolId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
