using PharmaStock.Data;

namespace PharmaStock.Business;

public class ProductManager
{
    private AppDbContext _context = new AppDbContext();

    public void AddProduct(Product product)
    {
        // Ödevde istenen Business Logic (İş Mantığı) örneği:
        // Eğer stok miktarı 0'dan küçükse ekleme yapma.
        if (product.StockAmount >= 0)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }
    }

    public List<Product> GetAllProducts()
    {
        return _context.Products.ToList();
    }
}

