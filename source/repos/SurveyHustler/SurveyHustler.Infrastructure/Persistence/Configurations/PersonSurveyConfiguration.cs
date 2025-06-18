using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class PersonSurveyConfiguration : IEntityTypeConfiguration<PersonSurvey>
    {
        public void Configure(EntityTypeBuilder<PersonSurvey> builder)
        {
            builder.ToTable(TableNames.PersonSurveys);

            builder.HasKey(x => new { x.PersonId, x.SurveyId });

        }
    }
}
