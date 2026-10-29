using Advertisement.Application.Enums;
using Advertisement.Domain.Common;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Entities.User;
using Advertisement.SharedKernel.Extensions;
using Advertisement.Domain.Enums;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Advertisement.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<User, Role, int, UserClaim, UserRole, UserLogin, RoleClaim, UserToken>
{
    public ApplicationDbContext(DbContextOptions options)
        : base(options)
    {
        base.SavingChanges += OnSavingChanges;
    }
    public override DbSet<User> Users { get; set; }
    public override DbSet<Role> Roles { get; set; }
    public override DbSet<UserClaim> UserClaims { get; set; }
    public override DbSet<UserRole> UserRoles { get; set; }
    public override DbSet<UserLogin> UserLogins { get; set; }
    public override DbSet<RoleClaim> RoleClaims { get; set; }
    public override DbSet<UserToken> UserTokens { get; set; }
    public DbSet<UserFcmToken> UserFcmTokens { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<DefaultProductSetting> DefaultProductSettings { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<TransactionCategory> TransactionCategories { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Activity> Activities { get; set; }
    public DbSet<WalkInPurchase> WalkInPurchases { get; set; }
    public DbSet<Return> Returns { get; set; }
    public DbSet<ReturnItem> ReturnItems { get; set; }
    public DbSet<PaidOut> PaidOuts { get; set; }
    public DbSet<Store> Stores { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<CaseSeries> CaseSeries { get; set; }
    public DbSet<CaseType> CaseTypes { get; set; }
    public DbSet<StockAdjustment> StockAdjustments { get; set; }
    public DbSet<UserPermission> UserPermissions { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<ProductStock> ProductStocks { get; set; }
    public DbSet<OrderPaymentMethodLog> OrderPaymentMethodLogs { get; set; }
    public DbSet<DeviceLog> DeviceLogs { get; set; }
    public DbSet<Model> Models { get; set; }
    public DbSet<Color> Colors { get; set; }
    public DbSet<ProductVariant> ProductVariants { get; set; }
    public DbSet<ApplicationApk> ApplicationApks { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerDevice> CustomerDevices { get; set; }
    public DbSet<StoreDevice> StoreDevices { get; set; }
    public DbSet<StoreTerminal> StoreTerminals { get; set; }
    public DbSet<CustomerDeviceStatusLog> CustomerDeviceStatusLogs { get; set; }
    public DbSet<WalkInPurchaseTransferLog> WalkInPurchaseTransferLogs { get; set; }
    public DbSet<BookRepair> BookRepairs { get; set; }
    public DbSet<QuickFixRequest> QuickFixRequests { get; set; }
    public DbSet<CustomerQuery> CustomerQueries { get; set; }
    public DbSet<PortalCartItem> PortalCartItems { get; set; }
    public DbSet<PortalSection> PortalSections { get; set; }
    public DbSet<Testimonial> Testimonials { get; set; }
    public DbSet<Faq> Faqs { get; set; }
    public DbSet<BlogPost> BlogPosts { get; set; }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        //LogActivities();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void OnSavingChanges(object sender, SavingChangesEventArgs e)
    {
        _cleanString();
        ConfigureEntityDates();
    }

    private void _cleanString()
    {
        var changedEntities = ChangeTracker.Entries()
            .Where(x => x.State == EntityState.Added || x.State == EntityState.Modified);
        foreach (var item in changedEntities)
        {
            if (item.Entity == null)
                continue;

            var properties = item.Entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && p.PropertyType == typeof(string));

            foreach (var property in properties)
            {
                var propName = property.Name;
                var val = (string)property.GetValue(item.Entity, null);

                if (val.HasValue())
                {
                    var newVal = val.Fa2En().FixPersianChars();
                    if (newVal == val)
                        continue;
                    property.SetValue(item.Entity, newVal, null);
                }
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);
        var entitiesAssembly = typeof(IEntity).Assembly;
        //modelBuilder.RegisterAllEntities<IEntity>(entitiesAssembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.AddRestrictDeleteBehaviorConvention();
        //modelBuilder.AddPluralizingTableNameConvention();
        SeedRoles(modelBuilder);
        SeedTransactionCategories(modelBuilder);
        SeedPermissions(modelBuilder);
    }

    private static void SeedPermissions(ModelBuilder modelBuilder)
    {
        var values = Enum.GetValues(typeof(AppPermission)).Cast<AppPermission>().ToList();
        var seed = values.Select(v => new Permission { Id = (int)v, Name = HumanizePermissionName(v.ToString()) });
        modelBuilder.Entity<Permission>().HasData(seed);
    }

    private static string HumanizePermissionName(String name)
    {
        if (string.IsNullOrWhiteSpace(name)) return name;
        // Insert spaces before capital letters following lowercase (e.g., PaidOuts -> Paid Outs)
        var result = Regex.Replace(name, "([a-z])([A-Z])", "$1 $2");
        // Handle acronym boundaries (e.g., ABCDef -> ABC Def)
        result = Regex.Replace(result, "([A-Z])([A-Z][a-z])", "$1 $2");
        return result.Trim();
    }

    private void ConfigureEntityDates()
    {
        var updatedEntities = ChangeTracker.Entries().Where(x =>
            x.Entity is ITimeModification && x.State == EntityState.Modified).Select(x => x.Entity as ITimeModification);

        var addedEntities = ChangeTracker.Entries().Where(x =>
            x.Entity is ITimeModification && x.State == EntityState.Added).Select(x => x.Entity as ITimeModification);

        foreach (var entity in updatedEntities)
        {
            if (entity != null)
            {
                entity.ModifiedDate = DateTime.UtcNow;
            }
        }

        foreach (var entity in addedEntities)
        {
            if (entity != null)
            {
                entity.CreatedTime = DateTime.UtcNow;
                entity.ModifiedDate = DateTime.UtcNow;
            }
        }
    }

    private static void SeedRoles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = 2,
                Name = TeamMemberRole.SalesMan.ToString(),
                NormalizedName = TeamMemberRole.SalesMan.ToString().Normalize(),
                DisplayName = "Sales Man",
                CreatedDate = new DateTime(2025, 6, 29, 11, 0, 22, 58, DateTimeKind.Utc)
            },
            new Role
            {
                Id = 3,
                Name = TeamMemberRole.Manager.ToString(),
                NormalizedName = TeamMemberRole.Manager.ToString().Normalize(),
                DisplayName = "Manager",
                CreatedDate = new DateTime(2025, 6, 29, 11, 0, 22, 58, DateTimeKind.Utc)
            },
             new Role
             {
                 Id = 1,
                 Name = TeamMemberRole.StoreAdmin.ToString(),
                 NormalizedName = TeamMemberRole.StoreAdmin.ToString().Normalize(),
                 DisplayName = "StoreAdmin",
                 CreatedDate = new DateTime(2025, 6, 29, 11, 0, 22, 58, DateTimeKind.Utc)
             }
        );
    }

    private static void SeedTransactionCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TransactionCategory>().HasData(
            new TransactionCategory
            {
                Id = 1,
                Name = "Salary",
            },
            new TransactionCategory
            {
                Id = 2,
                Name = "Office Supplies",
            },
            new TransactionCategory
            {
                Id = 3,
                Name = "Utilities",
            },
            new TransactionCategory
            {
                Id = 4,
                Name = "Marketing",
            },
            new TransactionCategory
            {
                Id = 5,
                Name = "Travel Expenses",
            },
            new TransactionCategory
            {
                Id = 6,
                Name = "Training and Development",
            }
        );
    }

    private void LogActivities()
    {
        var now = DateTime.UtcNow;
        var activities = new List<Activity>();

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                switch (entry.Entity)
                {
                    case Product project:
                        activities.Add(new Activity
                        {
                            EntityType = "Product",
                            EntityId = project.Id,
                            Title = "New product added",
                            Description = $"product \"{project.Name}\" created.",
                            IconColor = "bg-green-500",
                            CreatedTime = now
                        });
                        break;
                    case Order invoice:
                        activities.Add(new Activity
                        {
                            EntityType = "Order",
                            EntityId = invoice.Id,
                            Title = "Order created",
                            Description = $"Order #{invoice.Number} issued.",
                            IconColor = "bg-blue-500",
                            CreatedTime = now
                        });
                        break;
                    case Supplier client:
                        activities.Add(new Activity
                        {
                            EntityType = "Supplier",
                            EntityId = client.Id,
                            Title = "New supplier added",
                            Description = $"Supplier \"{client.Name}\" added.",
                            IconColor = "bg-orange-400",
                            CreatedTime = now
                        });
                        break;
                    case Transaction transaction:
                        activities.Add(new Activity
                        {
                            EntityType = "Transaction",
                            EntityId = transaction.Id,
                            Title = "Expense recorded",
                            Description = transaction.Description,
                            IconColor = "bg-red-500",
                            CreatedTime = now
                        });
                        break;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                // You can add update activities here if needed
            }
            else if (entry.State == EntityState.Deleted)
            {
                // You can add delete activities here if needed
            }
        }

        if (activities.Count is not 0)
        {
            Activities.AddRange(activities);
        }
    }
}