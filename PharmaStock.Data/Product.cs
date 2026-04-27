namespace PharmaStock.Data;

public class Product
{
    public int Id { get; set; } // Otomatik artan ID
    public string Name { get; set; } = string.Empty; // Ürün Adı
    public string Barcode { get; set; } = string.Empty; // Barkod
    public int StockAmount { get; set; } // Stok Adedi
    public decimal Price { get; set; } // Birim Fiyat
    public DateTime ExpiryDate { get; set; } // Son Kullanma Tarihi
}