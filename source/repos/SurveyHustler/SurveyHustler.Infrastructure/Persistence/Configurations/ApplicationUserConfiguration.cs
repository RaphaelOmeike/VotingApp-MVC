using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable(TableNames.ApplicationUsers);

            builder.HasQueryFilter(x => !x.IsDeleted);


            //builder.HasIndex(x => x.Email)
            //    .IsUnique();
            builder.HasIndex(x => x.IsDeleted)
                .HasFilter("IsDeleted = 0");
        }
    }
}
