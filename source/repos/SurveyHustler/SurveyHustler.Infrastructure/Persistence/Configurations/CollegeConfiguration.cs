using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class CollegeConfiguration : IEntityTypeConfiguration<College>
    {
        public void Configure(EntityTypeBuilder<College> builder)
        {
            builder.ToTable(TableNames.Colleges);

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.School)
                .WithMany(x => x.Colleges)
                .HasForeignKey(x => x.SchoolId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade); //automatic cascade delete by default

        }
    }
}
