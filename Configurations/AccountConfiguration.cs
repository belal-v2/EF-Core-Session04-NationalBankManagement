using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagement.Enums;
using NationalBankManagement.Models;

namespace NationalBankManagement.Configurations
{
    internal class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(a => a.AccountNumber);

            builder.Property(a => a.AccountNumber)
                .HasMaxLength(30);

            builder.Property(a => a.CurrentBalance)
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);

            builder.Property(a => a.AccountType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(a => a.OpeningDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(a => a.BranchCode)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Account
                {
                    AccountNumber = "2001-CUR",
                    CurrentBalance = 15400.00m,
                    AccountType = AccountType.Current,
                    OpeningDate = new DateTime(2024, 1, 10),
                    BranchCode = "CAI-01"
                },
                new Account
                {
                    AccountNumber = "3000-BUS",
                    CurrentBalance = 120000.00m,
                    AccountType = AccountType.Business,
                    OpeningDate = new DateTime(2024, 2, 20),
                    BranchCode = "ALX-01"
                }
            );
        }
    }
}
