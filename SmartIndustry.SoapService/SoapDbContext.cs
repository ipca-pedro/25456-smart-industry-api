using Microsoft.EntityFrameworkCore;
using SmartIndustry.SoapService.Models;

namespace SmartIndustry.SoapService.Data
{
    public class SoapDbContext : DbContext
    {
        public SoapDbContext(DbContextOptions<SoapDbContext> options) : base(options) { }
        public DbSet<InventoryPart> InventoryParts { get; set; }

        // Mapeamento simples para garantir que lê a tabela correta
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InventoryPart>(entity =>
            {
                entity.ToTable("inventoryparts"); // Nome em minúsculas no Postgres
                entity.HasKey(e => e.PartCode);
                entity.Property(e => e.PartCode).HasColumnName("partcode");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.StockQuantity).HasColumnName("stockquantity");
                entity.Property(e => e.Price).HasColumnName("price");
            });
        }
    }
}