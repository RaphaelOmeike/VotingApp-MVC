using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable(TableNames.Persons);

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.CurrentSession)
                .WithMany(x => x.Persons)
                .HasForeignKey(x => x.CurrentSessionId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade); //these cascade deletes ehn

            builder.HasIndex(x => x.Email)
                .IsUnique();
        }
    }
}
