using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagement.Enums;
using NationalBankManagement.Models;

namespace NationalBankManagement.Configurations
{
    internal class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });

            builder.Property(ca => ca.AccountNumber)
                .HasMaxLength(30);

            builder.Property(ca => ca.OwnershipType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(ca => ca.OwnershipStartDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(ca => ca.AccountStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new CustomerAccount
                {
                    CustomerId = 1,
                    AccountNumber = "2001-CUR",
                    OwnershipType = OwnershipType.Primary,
                    OwnershipStartDate = new DateTime(2024, 1, 10),
                    AccountStatus = AccountStatus.Active
                },
                new CustomerAccount
                {
                    CustomerId = 2,
                    AccountNumber = "3000-BUS",
                    OwnershipType = OwnershipType.Primary,
                    OwnershipStartDate = new DateTime(2024, 2, 20),
                    AccountStatus = AccountStatus.Active
                }
            );
        }
    }
}
