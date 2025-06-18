using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Constants;

namespace SurveyHustler.Infrastructure.Persistence.Configurations
{
    internal class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable(TableNames.Transactions);

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Wallet)
                .WithMany(x => x.Transactions)
                .OnDelete(DeleteBehavior.Restrict);

            //builder.HasIndex(x => x.TransactionReference)
            //    .IsUnique();
        }
    }
}
