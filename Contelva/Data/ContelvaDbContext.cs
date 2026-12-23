using System.Linq.Expressions;
using Contelva.Ledger;
using Contelva.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.Users;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;

namespace Contelva.Data;

public class ContelvaDbContext : AbpDbContext<ContelvaDbContext>
{

    public const string DbTablePrefix = "App";
    public const string DbSchema = null;

    public DbSet<TaxProfile> TaxProfiles { get; set; }

    public DbSet<Income> Incomes { get; set; }

    public DbSet<Expense> Expenses { get; set; }

    // Read by the filter in every query. Disabling it is only for restoring the demo.
    protected bool IsUserFilterEnabled => DataFilter?.IsEnabled<IUserOwned>() ?? true;

    protected Guid? CurrentUserId => LazyServiceProvider?.LazyGetRequiredService<ICurrentUser>().Id;

    public ContelvaDbContext(DbContextOptions<ContelvaDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigurePermissionManagement();
        builder.ConfigureBlobStoring();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();

        /* Configure your own entities here */

        builder.Entity<TaxProfile>(profile =>
        {
            profile.ToTable(DbTablePrefix + "TaxProfiles", DbSchema);
            profile.ConfigureByConvention();
            profile.Property(x => x.ActivityType).HasConversion<string>().HasMaxLength(20);
            profile.Property(x => x.PreviousYearNetIncome).HasPrecision(12, 2);
            profile.Property(x => x.PreviousYearWithheldPct).HasPrecision(5, 2);
            profile.Property(x => x.OpeningVatCredit).HasPrecision(12, 2);
            profile.Property(x => x.ReferenceTurnover).HasPrecision(12, 2);
            profile.Property(x => x.ReferenceTaxBalance).HasPrecision(12, 2);
            profile.Property(x => x.ReferenceInstalments).HasPrecision(12, 2);
            profile.HasIndex(x => new { x.UserId, x.Year }).IsUnique();
        });

        builder.Entity<Income>(income =>
        {
            income.ToTable(DbTablePrefix + "Incomes", DbSchema);
            income.ConfigureByConvention();
            income.Property(x => x.Number).HasMaxLength(Income.MaxNumberLength);
            income.Property(x => x.Customer).HasMaxLength(Income.MaxCustomerLength);
            income.Property(x => x.Base).HasPrecision(12, 2);
            income.Property(x => x.VatRate).HasPrecision(5, 2);
            income.Property(x => x.VatAmount).HasPrecision(12, 2);
            income.Property(x => x.WithholdingRate).HasPrecision(5, 2);
            income.Property(x => x.WithholdingAmount).HasPrecision(12, 2);
            income.Property(x => x.Source).HasConversion<string>().HasMaxLength(10);
            // Voiding an income frees its number.
            income.HasIndex(x => new { x.UserId, x.IssueYear, x.Number }).IsUnique()
                .HasFilter($"\"{nameof(Income.VoidedAt)}\" IS NULL");
            income.HasIndex(x => new { x.UserId, x.AccrualDate });
        });

        builder.Entity<Expense>(expense =>
        {
            expense.ToTable(DbTablePrefix + "Expenses", DbSchema);
            expense.ConfigureByConvention();
            expense.Property(x => x.Supplier).HasMaxLength(Expense.MaxSupplierLength);
            expense.Property(x => x.Concept).HasMaxLength(Expense.MaxConceptLength);
            expense.Property(x => x.Base).HasPrecision(12, 2);
            expense.Property(x => x.VatAmount).HasPrecision(12, 2);
            expense.Property(x => x.VatDeductiblePct).HasPrecision(5, 2);
            expense.Property(x => x.IncomeTaxDeductiblePct).HasPrecision(5, 2);
            expense.Property(x => x.Source).HasConversion<string>().HasMaxLength(10);
            expense.HasIndex(x => new { x.UserId, x.Date });
        });
    }

    protected override bool ShouldFilterEntity<TEntity>(IMutableEntityType entityType) =>
        typeof(IUserOwned).IsAssignableFrom(typeof(TEntity)) || base.ShouldFilterEntity<TEntity>(entityType);

    protected override Expression<Func<TEntity, bool>>? CreateFilterExpression<TEntity>(
        ModelBuilder modelBuilder, EntityTypeBuilder<TEntity> entityTypeBuilder)
    {
        var filter = base.CreateFilterExpression(modelBuilder, entityTypeBuilder);
        if (!typeof(IUserOwned).IsAssignableFrom(typeof(TEntity)))
        {
            return filter;
        }

        Expression<Func<TEntity, bool>> ownedByCurrentUser =
            entity => !IsUserFilterEnabled || EF.Property<Guid>(entity, nameof(IUserOwned.UserId)) == CurrentUserId;

        return filter is null
            ? ownedByCurrentUser
            : QueryFilterExpressionHelper.CombineExpressions(filter, ownedByCurrentUser);
    }
}

