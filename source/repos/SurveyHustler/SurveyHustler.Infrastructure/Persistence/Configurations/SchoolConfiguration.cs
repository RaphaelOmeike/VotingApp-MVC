using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class SchoolConfiguration : IEntityTypeConfiguration<School>
    {
        public void Configure(EntityTypeBuilder<School> builder)
        {
            builder.ToTable(TableNames.Schools);

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.CurrentSession)
                .WithMany(x => x.Schools)
                .HasForeignKey(x => x.CurrentSessionId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}
