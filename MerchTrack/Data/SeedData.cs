using Microsoft.AspNetCore.Identity;
using MerchTrack.Models;

namespace MerchTrack.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roleNames = { "SuperAdmin", "Admin", "Manager", "Staff" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            await CreateUser(userManager, "superadmin@merchtrack.com", "Super@123", "SuperAdmin");
            await CreateUser(userManager, "admin@merchtrack.com", "Admin@123", "Admin");
            await CreateUser(userManager, "manager@merchtrack.com", "Manager@123", "Manager");
            await CreateUser(userManager, "staff@merchtrack.com", "Staff@123", "Staff");

            if (!context.Products.Any())
            {
                var categories = context.Categories.ToList();

                context.Products.AddRange(
                    new Product
                    {
                        ProductCode = "TS-001",
                        ProductName = "Classic Logo T-Shirt",
                        Description = "100% Cotton, Comfortable Fit",
                        UnitPrice = 299.99m,
                        CostPrice = 150.00m,
                        QuantityInStock = 50,
                        ReorderLevel = 5,
                        Unit = "Piece",
                        CategoryId = categories.FirstOrDefault(c => c.CategoryName == "T-Shirts")?.CategoryId ?? 1,
                        IsActive = true,
                        DateAdded = DateTime.Now,
                        CreatedBy = "system"
                    },
                    new Product
                    {
                        ProductCode = "HD-001",
                        ProductName = "Premium Hoodie",
                        Description = "Warm and Cozy, Premium Quality",
                        UnitPrice = 599.99m,
                        CostPrice = 300.00m,
                        QuantityInStock = 30,
                        ReorderLevel = 3,
                        Unit = "Piece",
                        CategoryId = categories.FirstOrDefault(c => c.CategoryName == "Hoodies")?.CategoryId ?? 2,
                        IsActive = true,
                        DateAdded = DateTime.Now,
                        CreatedBy = "system"
                    },
                    new Product
                    {
                        ProductCode = "CP-001",
                        ProductName = "Baseball Cap",
                        Description = "Adjustable, One Size Fits Most",
                        UnitPrice = 199.99m,
                        CostPrice = 80.00m,
                        QuantityInStock = 100,
                        ReorderLevel = 10,
                        Unit = "Piece",
                        CategoryId = categories.FirstOrDefault(c => c.CategoryName == "Caps")?.CategoryId ?? 3,
                        IsActive = true,
                        DateAdded = DateTime.Now,
                        CreatedBy = "system"
                    },
                    new Product
                    {
                        ProductCode = "AC-001",
                        ProductName = "Metal Keychain",
                        Description = "Stainless Steel Keychain with Logo",
                        UnitPrice = 99.99m,
                        CostPrice = 30.00m,
                        QuantityInStock = 200,
                        ReorderLevel = 20,
                        Unit = "Piece",
                        CategoryId = categories.FirstOrDefault(c => c.CategoryName == "Accessories")?.CategoryId ?? 4,
                        IsActive = true,
                        DateAdded = DateTime.Now,
                        CreatedBy = "system"
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Customers.Any())
            {
                context.Customers.AddRange(
                    new Customer
                    {
                        CustomerName = "John Doe",
                        ContactPerson = "John Doe",
                        Email = "john@example.com",
                        Phone = "123-456-7890",
                        Address = "123 Main St",
                        IsActive = true
                    },
                    new Customer
                    {
                        CustomerName = "Jane Smith",
                        ContactPerson = "Jane Smith",
                        Email = "jane@example.com",
                        Phone = "098-765-4321",
                        Address = "456 Oak Ave",
                        IsActive = true
                    }
                );
                await context.SaveChangesAsync();
            }
        }

        private static async Task CreateUser(UserManager<IdentityUser> userManager,
            string email, string password, string role)
        {
            if (await userManager.FindByEmailAsync(email) == null)
            {
                var user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }
}