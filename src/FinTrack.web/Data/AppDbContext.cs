using FinTrack.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Investment> Investments => Set<Investment>();
    public DbSet<PhysicalAsset> PhysicalAssets => Set<PhysicalAsset>();
    public DbSet<Liability> Liabilities => Set<Liability>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.RoleLevel).HasDefaultValue(1);
            e.Property(x => x.BaseCurrency).HasDefaultValue("EUR");
            e.Property(x => x.IsActive).HasDefaultValue(true);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_users_role_level", "\"role_level\" IN (0, 1, 2)");
                t.HasCheckConstraint("CK_users_base_currency", "\"base_currency\" = 'EUR'");
            });
        });

        b.Entity<Account>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.AccountType });
            e.Property(x => x.IsIncludedInNetWorth).HasDefaultValue(true);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            e.HasOne(x => x.User).WithMany(u => u.Accounts)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_accounts_account_type", "\"account_type\" IN ('BANK', 'CASH', 'WALLET')");
                t.HasCheckConstraint("CK_accounts_currency", "\"currency\" = 'EUR'");
            });
        });

        b.Entity<Investment>(e =>
        {
            e.HasIndex(x => x.UserId);
            e.Property(x => x.Quantity).HasPrecision(18, 8);
            e.Property(x => x.PurchasePriceEur).HasPrecision(15, 2);
            e.Property(x => x.CurrentPriceEur).HasPrecision(15, 2);
            e.Property(x => x.IsActive).HasDefaultValue(true);
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");
            e.HasOne(x => x.User).WithMany(u => u.Investments)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_investments_asset_type", "\"asset_type\" IN ('STOCK', 'ETF', 'CRYPTO')");
                t.HasCheckConstraint("CK_investments_quantity", "\"quantity\" >= 0");
                t.HasCheckConstraint("CK_investments_purchase_price", "\"purchase_price_eur\" >= 0");
                t.HasCheckConstraint("CK_investments_current_price", "\"current_price_eur\" >= 0");
            });
        });

        b.Entity<PhysicalAsset>(e =>
        {
            e.HasIndex(x => x.UserId);
            e.Property(x => x.EstimatedValueEur).HasPrecision(15, 2);
            e.Property(x => x.IsInsured).HasDefaultValue(false);
            e.Property(x => x.AcquiredAt).HasDefaultValueSql("now()");
            e.HasOne(x => x.User).WithMany(u => u.PhysicalAssets)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_physical_assets_asset_category",
                    "\"asset_category\" IN ('REAL ESTATE', 'VEHICLE', 'VALUABLES')");
                t.HasCheckConstraint("CK_physical_assets_estimated_value", "\"estimated_value_eur\" >= 0");
                t.HasCheckConstraint("CK_physical_assets_ownership", "\"ownership_percentage\" BETWEEN 1 AND 100");
            });
        });

        b.Entity<Liability>(e =>
        {
            e.HasIndex(x => x.UserId);
            e.Property(x => x.TotalOwedEur).HasPrecision(15, 2);
            e.Property(x => x.InterestRate).HasPrecision(5, 2);
            e.Property(x => x.MonthlyPaymentEur).HasPrecision(15, 2).HasDefaultValue(0m);
            e.Property(x => x.IsActive).HasDefaultValue(true);
            e.HasOne(x => x.User).WithMany(u => u.Liabilities)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_liabilities_liability_type", "\"liability_type\" IN ('MORTGAGE', 'LOAN', 'DEBT')");
                t.HasCheckConstraint("CK_liabilities_total_owed", "\"total_owed_eur\" >= 0");
                t.HasCheckConstraint("CK_liabilities_interest_rate", "\"interest_rate\" BETWEEN 0 AND 100");
                t.HasCheckConstraint("CK_liabilities_monthly_payment", "\"monthly_payment_eur\" >= 0");
            });
        });

        b.Entity<Transaction>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.ExecutedAt });
            e.Property(x => x.Amount).HasPrecision(15, 2);
            e.Property(x => x.Category).HasDefaultValue("OTHER");
            e.Property(x => x.IsRecurring).HasDefaultValue(false);
            e.Property(x => x.ExecutedAt).HasDefaultValueSql("now()");
            e.HasOne(x => x.User).WithMany(u => u.Transactions)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Account).WithMany(a => a.Transactions)
                .HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.SetNull);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_transactions_category",
                    "\"category\" IN ('SALARY','FOOD','HOUSING','TRANSPORT','UTILITIES','SUBSCRIPTION','HEALTH','ENTERTAINMENT','TRAVEL','OTHER')");
                t.HasCheckConstraint("CK_transactions_transaction_type", "\"transaction_type\" IN ('INCOME', 'EXPENSE')");
                t.HasCheckConstraint("CK_transactions_amount", "\"amount\" >= 0.01");
                t.HasCheckConstraint("CK_transactions_currency", "\"currency\" = 'EUR'");
            });
        });

        base.OnModelCreating(b);
    }
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Force all DateTime properties to be UTC before saving
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is Liability || e.Entity is Transaction || e.Entity is PhysicalAsset || e.Entity is Investment || e.Entity is Account || e.Entity is User);

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                foreach (var property in entry.Properties)
                {
                    if (property.Metadata.ClrType == typeof(DateTime) && property.CurrentValue != null)
                    {
                        var dt = (DateTime)property.CurrentValue;
                        if (dt.Kind == DateTimeKind.Unspecified)
                        {
                            // If it's unspecified, treat it as UTC
                            property.CurrentValue = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        }
                        else if (dt.Kind == DateTimeKind.Local)
                        {
                            // If it's local, convert it to UTC
                            property.CurrentValue = dt.ToUniversalTime();
                        }
                    }
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}