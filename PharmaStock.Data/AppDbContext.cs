using Microsoft.EntityFrameworkCore;

namespace PharmaStock.Data;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; } // Ürünler tablomuz

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Mac kullandığın için SQLite kullanmak çok daha kolay ve hızlıdır ödev için.
        // Bu komut proje klasöründe "EczaneStok.db" adında bir veritabanı dosyası oluşturur.
        optionsBuilder.UseSqlite("Data Source=EczaneStok.db");
    }
}