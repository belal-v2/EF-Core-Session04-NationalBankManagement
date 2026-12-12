using Microsoft.EntityFrameworkCore;
using NationalBankManagement.Contexts;
using NationalBankManagement.Enums;
using NationalBankManagement.Models;
using System.Globalization;

namespace NationalBankManagement
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using BankDbContext dbContext = new BankDbContext();
            await dbContext.Database.MigrateAsync();

            bool running = true;
            while (running)
            {
                ClearScreen();
                PrintMenu();

                string choice = (Console.ReadLine() ?? string.Empty).Trim();

                switch (choice)
                {
                    case "1":
                        await AddCustomerAsync(dbContext);
                        Pause();
                        break;

                    case "2":
                        await OpenAccountAsync(dbContext);
                        Pause();
                        break;

                    case "3":
                        await UpdateAccountStatusAsync(dbContext);
                        Pause();
                        break;

                    case "4":
                        await RemoveAccountFromCustomerAsync(dbContext);
                        Pause();
                        break;

                    case "5":
                        await ListAllCustomersAsync(dbContext);
                        Pause();
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        WriteError("Invalid choice. Please enter a number from 0 to 5.");
                        Pause();
                        break;
                }
            }
        }

        #region Menu Display

        static void PrintMenu()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("    National Bank - Management");
            Console.WriteLine("=========================================");
            Console.WriteLine("  1) Add a new Customer");
            Console.WriteLine("  2) Open a new Account for a Customer");
            Console.WriteLine("  3) Update Account Status (Active / Closed)");
            Console.WriteLine("  4) Remove an Account from a Customer");
            Console.WriteLine("  5) List all Customers (with accounts)");
            Console.WriteLine("  0) Exit");
            Console.WriteLine("-----------------------------------------");
            Console.Write("  Enter choice: ");
        }

        static void ClearScreen()
        {
            try
            {
                Console.Clear();
            }
            catch
            {
                // Ignore if console output is redirected
            }
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press any key to return to the menu...");
            try
            {
                Console.ReadKey(true);
            }
            catch
            {
                Console.ReadLine();
            }
        }

        static void WriteSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        static void WriteInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        #endregion

        #region Input Helpers

        static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                WriteError("This field cannot be empty. Please try again.");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int value) && value > 0)
                    return value;

                WriteError("Please enter a valid positive number.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    return date;

                WriteError("Invalid date format. Please use yyyy-MM-dd (example: 2000-01-25).");
            }
        }

        static string ReadEmail(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input) && input.Contains('@') && input.Contains('.'))
                    return input;

                WriteError("Please enter a valid email address (example: name@domain.com).");
            }
        }

        static CustomerType ReadCustomerType()
        {
            Console.WriteLine("Customer Type:");
            Console.WriteLine("    1) Individual");
            Console.WriteLine("    2) Business");

            while (true)
            {
                Console.Write("Choice: ");
                string? input = Console.ReadLine()?.Trim();
                if (input == "1") return CustomerType.Individual;
                if (input == "2") return CustomerType.Business;

                WriteError("Please enter 1 or 2.");
            }
        }

        static AccountType ReadAccountType()
        {
            Console.WriteLine("Account Type:");
            Console.WriteLine("    1) Savings");
            Console.WriteLine("    2) Current");
            Console.WriteLine("    3) Business");

            while (true)
            {
                Console.Write("Choice: ");
                string? input = Console.ReadLine()?.Trim();
                if (input == "1") return AccountType.Savings;
                if (input == "2") return AccountType.Current;
                if (input == "3") return AccountType.Business;

                WriteError("Please enter 1, 2, or 3.");
            }
        }

        static OwnershipType ReadOwnershipType()
        {
            Console.WriteLine("Ownership Role:");
            Console.WriteLine("    1) Primary");
            Console.WriteLine("    2) CoHolder");

            while (true)
            {
                Console.Write("Choice: ");
                string? input = Console.ReadLine()?.Trim();
                if (input == "1") return OwnershipType.Primary;
                if (input == "2") return OwnershipType.CoHolder;

                WriteError("Please enter 1 or 2.");
            }
        }

        static AccountStatus ReadAccountStatus()
        {
            Console.WriteLine("New Status:");
            Console.WriteLine("    1) Active");
            Console.WriteLine("    2) Closed");

            while (true)
            {
                Console.Write("Choice: ");
                string? input = Console.ReadLine()?.Trim();
                if (input == "1") return AccountStatus.Active;
                if (input == "2") return AccountStatus.Closed;

                WriteError("Please enter 1 or 2.");
            }
        }

        #endregion

        #region Menu Operations

        // 1) Add a new Customer
        static async Task AddCustomerAsync(BankDbContext dbContext)
        {
            Console.WriteLine("\n--- Add New Customer ---");

            string fullName = ReadRequiredString("Full Name     : ");
            string nationalId = ReadRequiredString("National ID   : ");

            if (await dbContext.Customers.AnyAsync(c => c.NationalId == nationalId))
            {
                WriteError($"A customer with National ID '{nationalId}' already exists.");
                return;
            }

            DateTime dateOfBirth = ReadDate("Date of Birth : (yyyy-MM-dd) ");
            string email = ReadEmail("Email         : ");

            if (await dbContext.Customers.AnyAsync(c => c.Email == email))
            {
                WriteError($"A customer with Email '{email}' already exists.");
                return;
            }

            string phone = ReadRequiredString("Phone         : ");
            string address = ReadRequiredString("Address       : ");
            CustomerType customerType = ReadCustomerType();

            Customer customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            dbContext.Customers.Add(customer);
            await dbContext.SaveChangesAsync();

            Console.WriteLine();
            WriteSuccess($"Customer created successfully. CustomerId = {customer.Id}");
        }

        // 2) Open a new Account for a Customer
        static async Task OpenAccountAsync(BankDbContext dbContext)
        {
            Console.WriteLine("\n--- Open New Account ---");

            string accountNumber = ReadRequiredString("Account Number : ");
            AccountType accountType = ReadAccountType();
            string branchCode = ReadRequiredString("Branch Code    : ");
            int customerId = ReadInt("Customer Id    : ");
            OwnershipType ownershipRole = ReadOwnershipType();

            WriteInfo($"Validating branch '{branchCode}' and customer #{customerId}...");

            Branch? branch = await dbContext.Branches.FindAsync(branchCode);
            if (branch is null)
            {
                WriteError($"Branch '{branchCode}' was not found.");
                return;
            }

            Customer? customer = await dbContext.Customers.FindAsync(customerId);
            if (customer is null)
            {
                WriteError($"Customer #{customerId} was not found.");
                return;
            }

            Account? existingAccount = await dbContext.Accounts.FindAsync(accountNumber);
            if (existingAccount is not null)
            {
                CustomerAccount? existingLink = await dbContext.CustomerAccounts.FindAsync(customerId, accountNumber);
                if (existingLink is not null)
                {
                    WriteError($"Customer {customerId} is already linked to account '{accountNumber}'.");
                    return;
                }

                CustomerAccount jointLink = new CustomerAccount
                {
                    CustomerId = customerId,
                    AccountNumber = accountNumber,
                    OwnershipType = ownershipRole,
                    OwnershipStartDate = DateTime.Now,
                    AccountStatus = AccountStatus.Active
                };

                dbContext.CustomerAccounts.Add(jointLink);
                await dbContext.SaveChangesAsync();

                WriteSuccess($"Existing account '{accountNumber}' linked to customer {customerId} as {ownershipRole} owner.");
                return;
            }

            Account account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                CurrentBalance = 0m,
                OpeningDate = DateTime.Now,
                BranchCode = branch.Code
            };

            CustomerAccount customerAccount = new CustomerAccount
            {
                CustomerId = customer.Id,
                AccountNumber = account.AccountNumber,
                OwnershipType = ownershipRole,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            };

            dbContext.Accounts.Add(account);
            dbContext.CustomerAccounts.Add(customerAccount);
            await dbContext.SaveChangesAsync();

            WriteSuccess($"Account '{account.AccountNumber}' created and linked to customer {customer.Id} as {ownershipRole} owner.");
        }

        // 3) Update Account Status (Active / Closed)
        static async Task UpdateAccountStatusAsync(BankDbContext dbContext)
        {
            Console.WriteLine("\n--- Update Account Status ---");

            string accountNumber = ReadRequiredString("Account Number : ");
            int customerId = ReadInt("Customer Id    : ");

            // Composite key order in CustomerAccountConfiguration: { CustomerId, AccountNumber }
            CustomerAccount? customerAccount = await dbContext.CustomerAccounts.FindAsync(customerId, accountNumber);
            if (customerAccount is null)
            {
                WriteError($"No ownership record found for customer #{customerId} and account '{accountNumber}'.");
                return;
            }

            AccountStatus newStatus = ReadAccountStatus();
            customerAccount.AccountStatus = newStatus;
            await dbContext.SaveChangesAsync();

            WriteSuccess($"Status updated to {newStatus}.");
        }

        // 4) Remove an Account from a Customer
        static async Task RemoveAccountFromCustomerAsync(BankDbContext dbContext)
        {
            Console.WriteLine("\n--- Remove Account From Customer ---");

            string accountNumber = ReadRequiredString("Account Number : ");
            int customerId = ReadInt("Customer Id    : ");

            CustomerAccount? customerAccount = await dbContext.CustomerAccounts.FindAsync(customerId, accountNumber);
            if (customerAccount is null)
            {
                WriteError($"No ownership record found for customer #{customerId} and account '{accountNumber}'.");
                return;
            }

            dbContext.CustomerAccounts.Remove(customerAccount);
            await dbContext.SaveChangesAsync();

            Console.WriteLine();
            WriteSuccess("Ownership link deleted.");

            // If no other customer owns this account, remove the orphaned account row too
            bool hasOtherOwners = await dbContext.CustomerAccounts.AnyAsync(ca => ca.AccountNumber == accountNumber);
            if (!hasOtherOwners)
            {
                Account? account = await dbContext.Accounts.FindAsync(accountNumber);
                if (account is not null)
                {
                    dbContext.Accounts.Remove(account);
                    await dbContext.SaveChangesAsync();
                    WriteInfo($"  That was the last owner - account '{accountNumber}' was also removed.");
                }
            }
        }

        // 5) List all Customers (with accounts) using Eager Loading
        static async Task ListAllCustomersAsync(BankDbContext dbContext)
        {
            Console.WriteLine("\n--- All Customers ---\n");

            List<Customer> customers = await dbContext.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .OrderBy(c => c.Id)
                .ToListAsync();

            if (customers.Count == 0)
            {
                Console.WriteLine("  (no customers found)");
                return;
            }

            foreach (Customer customer in customers)
            {
                Console.WriteLine($"  #{customer.Id} {customer.FullName} ({customer.CustomerType})");

                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("      (no accounts)");
                    continue;
                }

                foreach (CustomerAccount link in customer.CustomerAccounts)
                {
                    Console.WriteLine(
                        $"      {link.AccountNumber,-10} {link.Account.AccountType,-9} Balance: {link.Account.CurrentBalance,10:N2}   {link.OwnershipType,-8} {link.AccountStatus,-7} @ {link.Account.Branch.Name}");
                }
            }
        }

        #endregion
    }
}
