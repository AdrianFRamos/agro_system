using Microsoft.EntityFrameworkCore; 
using CoreFiscal.Api.Models; 

namespace CoreFiscal.Api.Data 
{ 
    public class ApplicationDbContext : DbContext 
    { 
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) 
        { 
        } 

        public DbSet<NFe> NFes { get; set; } 
        public DbSet<ItemNFe> ItemNFes { get; set; } 
        public DbSet<NFCe> NFCes { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        { 
            base.OnModelCreating(modelBuilder); 

            modelBuilder.Entity<NFe>() 
                .HasMany(n => n.Itens) 
                .WithOne(i => i.NFe) 
                .HasForeignKey(i => i.NFeId); 

            // Configurações para o esquema fiscal 
            modelBuilder.Entity<NFe>().ToTable("NFes", "fiscal"); 
            modelBuilder.Entity<ItemNFe>().ToTable("ItemNFes", "fiscal"); 
            modelBuilder.Entity<NFCe>().ToTable("NFCes", "fiscal"); 
        } 
    } 
}

