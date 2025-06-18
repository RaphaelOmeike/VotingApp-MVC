using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class ConditionConfiguration : IEntityTypeConfiguration<Condition>
    {
        public void Configure(EntityTypeBuilder<Condition> builder)
        {
            builder.ToTable(TableNames.Conditions);

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}
