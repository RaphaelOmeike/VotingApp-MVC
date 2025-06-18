using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class SurveyConfiguration : IEntityTypeConfiguration<Survey>
    {
        public void Configure(EntityTypeBuilder<Survey> builder)
        {
            builder.ToTable(TableNames.Surveys);

            builder.HasKey(x => x.Id);

            builder.HasMany(x => x.Conditions)
                .WithMany(x => x.Surveys); //many to many relationship without join entity

            builder.HasMany(x => x.Persons)
                .WithMany(x => x.Surveys)
                .UsingEntity<PersonSurvey>();

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}
