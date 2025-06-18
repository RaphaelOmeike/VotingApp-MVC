using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class AccountDetailConfiguration : IEntityTypeConfiguration<AccountDetail>
    {
        public void Configure(EntityTypeBuilder<AccountDetail> builder)
        {
            builder.ToTable(TableNames.AccountDetails);

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Wallet)
                .WithMany(x => x.AccountDetails)
                .HasForeignKey(x => x.WalletId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
