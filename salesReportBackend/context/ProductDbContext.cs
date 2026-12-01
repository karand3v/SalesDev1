using Microsoft.EntityFrameworkCore;
using salesReportBackend.models;

namespace salesReportBackend.context
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options)
            : base(options)
        {
        }

        public DbSet<SalesManagementData> SalesManagementData =>
            Set<SalesManagementData>();

        public DbSet<SalesManagementRow> SalesManagementRows =>
            Set<SalesManagementRow>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SalesManagementData>(entity =>
            {
                entity.HasKey(document => document.Id);

                entity.HasMany(document => document.Rows)
                    .WithOne(row => row.Document)
                    .HasForeignKey(row => row.SalesManagementDataId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(document => new
                {
                    document.UserId,
                    document.CreatedAt
                });

                entity.Property(document => document.VoucherNo)
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<SalesManagementRow>(entity =>
            {
                entity.HasKey(row => row.Id);

                entity.HasIndex(row => new
                {
                    row.SalesManagementDataId,
                    row.LineNo
                }).IsUnique();

                entity.Property(row => row.ItemDetail)
                    .HasMaxLength(300)
                    .IsRequired();

                entity.Property(row => row.Qty)
                    .HasPrecision(14, 3);

                entity.Property(row => row.Rate)
                    .HasPrecision(14, 4);
            });
        }
    }
}