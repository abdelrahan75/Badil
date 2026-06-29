using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Badil.Domain.Entity;
using Badil.Domain.Enum;
using Badil.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Badil.Infrastructure.Seeding
{
    public static class AppDbSeeder
    {
        public static async Task SeedAsync(AppDbContext context, UserManager<AppUser> userManager)
        {
            // Apply pending migrations if any
            if (context.Database.IsSqlServer())
            {
                await context.Database.MigrateAsync();
            }

            // 1. Seed Users
            if (!userManager.Users.Any(u => u.Email == "admin@badil.com"))
            {
                var adminUser = new AppUser
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                    UserName = "admin@badil.com",
                    Email = "admin@badil.com",
                    FirstName = "System",
                    LastName = "Admin",
                    Role = UserRole.SuperAdmin,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    EmailConfirmed = true
                };

                var factoryUser1 = new AppUser
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                    UserName = "factory1@example.com",
                    Email = "factory1@example.com",
                    FirstName = "Ali",
                    LastName = "Ahmed",
                    Role = UserRole.User,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    EmailConfirmed = true
                };

                var factoryUser2 = new AppUser
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                    UserName = "factory2@example.com",
                    Email = "factory2@example.com",
                    FirstName = "Sara",
                    LastName = "Kamal",
                    Role = UserRole.User,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(adminUser, "Admin@123");
                await userManager.CreateAsync(factoryUser1, "Factory@123");
                await userManager.CreateAsync(factoryUser2, "Factory@123");

                // 2. Seed Companies
                var company1 = new Company
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    UserId = factoryUser1.Id,
                    Name = "Green Plastics LLC",
                    Sector = "Manufacturing",
                    Address = "10 Industrial Zone, Cairo",
                    Location = new GeoLocation(30.0444, 31.2357),
                    IsVerified = false,
                    TaxRegistrationNumber = "123-456-789",
                    CommercialRegisterNumber = "987654",
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                };

                var company2 = new Company
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    UserId = factoryUser2.Id,
                    Name = "Eco Metals Factory",
                    Sector = "Recycling",
                    Address = "5th Settlement, Cairo",
                    Location = new GeoLocation(30.0131, 31.4243),
                    IsVerified = true,
                    TaxRegistrationNumber = "987-654-321",
                    CommercialRegisterNumber = "123456",
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                };

                await context.Companies.AddRangeAsync(company1, company2);
                await context.SaveChangesAsync();

                // 3. Seed Verification Requests
                var verification1 = new VerificationRequest
                {
                    Id = Guid.NewGuid(),
                    CompanyId = company1.Id,
                    DocumentUrls = new List<string> { "https://example.com/tax-doc.pdf", "https://example.com/cr-doc.pdf" },
                    Status = VerificationStatus.Pending,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                };

                var verification2 = new VerificationRequest
                {
                    Id = Guid.NewGuid(),
                    CompanyId = company2.Id,
                    DocumentUrls = new List<string> { "https://example.com/verified-doc.pdf" },
                    Status = VerificationStatus.Approved,
                    ReviewedByAdminId = adminUser.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-15)
                };

                await context.VerificationRequests.AddRangeAsync(verification1, verification2);

                // 4. Seed Waste Listings
                var wasteListing = new WasteListing
                {
                    Id = Guid.NewGuid(),
                    UserId = factoryUser2.Id,
                    MaterialType = "Aluminum",
                    AIStandardizedTag = "scrap-metal",
                    Description = "Clean, compressed scrap aluminum ready for recycling.",
                    Quantity = 5000,
                    SuggestedPrice = 120,
                    Status = ListingStatus.Available,
                    IsVisuallyValidated = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),

			ImageUrls = new List<string> { "https://example.com/aluminum-scrap.jpg" }
                };

                await context.WasteListings.AddAsync(wasteListing);
                await context.SaveChangesAsync();

                // 5. Seed Transactions & Disputes
                var transaction = new Transaction
                {
                    Id = Guid.NewGuid(),
                    ListingId = wasteListing.Id,
                    BuyerId = factoryUser1.Id,
                    SellerId = factoryUser2.Id,
                    AgreedPrice = 600000,
                    EscrowState = EscrowStatus.FundsLocked,
                    IsSampleRequest = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                };

                await context.Transactions.AddAsync(transaction);
                await context.SaveChangesAsync();

                var openDispute = new DisputeTicket
                {
                    Id = Guid.NewGuid(),
                    TransactionId = transaction.Id,
                    RaisedByUserId = factoryUser1.Id,
                    Reason = "The aluminum shipment arrived contaminated with iron scraps.",
                    Status = DisputeStatus.open,
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                };

                var resolvedDispute = new DisputeTicket
                {
                    Id = Guid.NewGuid(),
                    TransactionId = transaction.Id,
                    RaisedByUserId = factoryUser2.Id,
                    Reason = "Buyer refused to release funds after delivery.",
                    Status = DisputeStatus.Resolved,
                    AdminResolutionRemarks = "Funds released to seller based on signed delivery receipt.",
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                };

                await context.DisputeTickets.AddRangeAsync(openDispute, resolvedDispute);
                await context.SaveChangesAsync();
            }
        }
    }
}
