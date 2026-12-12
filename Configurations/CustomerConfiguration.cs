using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagement.Enums;
using NationalBankManagement.Models;

namespace NationalBankManagement.Configurations
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.NationalId)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(c => c.NationalId)
                .IsUnique();

            builder.Property(c => c.DateOfBirth)
                .IsRequired();

            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.HasIndex(c => c.Email)
                .IsUnique();

            builder.Property(c => c.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.Address)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(c => c.CustomerType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.HasData(
                new Customer
                {
                    Id = 1,
                    FullName = "Ahmed Ali",
                    NationalId = "29501011234567",
                    DateOfBirth = new DateTime(1995, 1, 1),
                    Email = "ahmed.ali@gmail.com",
                    PhoneNumber = "01012345678",
                    Address = "10 Nasr City, Cairo",
                    CustomerType = CustomerType.Individual
                },
                new Customer
                {
                    Id = 2,
                    FullName = "Nile Trading LLC",
                    NationalId = "30001019876543",
                    DateOfBirth = new DateTime(2015, 5, 10),
                    Email = "info@niletrading.com",
                    PhoneNumber = "01198765432",
                    Address = "25 Smouha, Alexandria",
                    CustomerType = CustomerType.Business
                }
            );
        }
    }
}
