using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagement.Models;

namespace NationalBankManagement.Configurations
{
    internal class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.HasIndex(m => m.Email)
                .IsUnique();

            builder.Property(m => m.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(m => m.HireDate)
                .IsRequired();

            builder.HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Hassan Mahmoud",
                    Email = "hassan.mahmoud@nationalbank.com",
                    PhoneNumber = "01001112233",
                    HireDate = new DateTime(2020, 3, 1)
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Nadia Samir",
                    Email = "nadia.samir@nationalbank.com",
                    PhoneNumber = "01004445566",
                    HireDate = new DateTime(2021, 6, 15)
                }
            );
        }
    }
}
