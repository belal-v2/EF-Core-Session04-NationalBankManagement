using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagement.Models;

namespace NationalBankManagement.Configurations
{
    internal class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(t => t.TransactionNumber);

            builder.Property(t => t.TransactionNumber)
                .HasMaxLength(30);

            builder.Property(t => t.TransactionDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(t => t.Amount)
                .HasPrecision(18, 2);

            builder.Property(t => t.TransactionType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(t => t.Note)
                .HasMaxLength(300);

            builder.Property(t => t.AccountNumber)
                .IsRequired()
                .HasMaxLength(30);

            builder.HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
