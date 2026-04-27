using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using PharmaStock.Business;
using PharmaStock.Data;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 1. SAYFA: Listeleme (Ana Sayfa)
app.MapGet("/", () => {
    var manager = new ProductManager();
    var products = manager.GetAllProducts();
    
    var html = "<html><head><meta charset='utf-8'></head><body>";
    html += "<h1>💊 Eczane Stok Takip Sistemi</h1>";
    html += "<table border='1' cellpadding='10'><tr><th>&Uuml;r&uuml;n</th><th>Barkod</th><th>Adet</th><th>Fiyat</th></tr>";
    
    foreach(var p in products) {
        html += $"<tr><td>{p.Name}</td><td>{p.Barcode}</td><td>{p.StockAmount}</td><td>{p.Price} TL</td></tr>";
    }
    
    html += "</table><br>";
    html += "<a href='/ekle'>[+] Yeni &Uuml;r&uuml;n Kaydet</a> | <a href='/analiz'>📊 Stok Analizi</a>";
    html += "</body></html>";
    return Microsoft.AspNetCore.Http.Results.Content(html, "text/html; charset=utf-8");
});

// 2. SAYFA: Ürün Ekleme Formu
app.MapGet("/ekle", () => {
    var html = "<html><head><meta charset='utf-8'></head><body>";
    html += "<h2>Yeni &Uuml;r&uuml;n Kaydı</h2>"; // Ürün kelimesi düzeltildi
    html += "<form action='/kaydet' method='get'>";
    html += "İsim: <input name='name' required><br><br>";
    html += "Barkod: <input name='barcode' required><br><br>";
    html += "Adet: <input name='amount' type='number' required><br><br>";
    html += "Fiyat: <input name='price' step='0.01' required><br><br>";
    html += "<button type='submit'>Veritabanına Kaydet</button>";
    html += "</form><br><a href='/'>Geri D&ouml;n</a></body></html>";
    return Microsoft.AspNetCore.Http.Results.Content(html, "text/html; charset=utf-8");
});

// Form Kaydetme ve Analiz kısımları aynı kalabilir...
app.MapGet("/kaydet", (string name, string barcode, int amount, decimal price) => {
    var manager = new ProductManager();
    manager.AddProduct(new Product { Name = name, Barcode = barcode, StockAmount = amount, Price = price });
    return Microsoft.AspNetCore.Http.Results.Redirect("/");
});

app.MapGet("/analiz", () => {
    var manager = new ProductManager();
    var products = manager.GetAllProducts();
    string[] analiz = { $"Toplam &Ccedil;eşit: {products.Count}", $"Toplam Stok: {products.Sum(p => p.StockAmount)}", "Sistem Durumu: Aktif" };
    var html = "<html><head><meta charset='utf-8'></head><body><h2>Stok Analizi</h2><ul>";
    foreach(var item in analiz) html += $"<li>{item}</li>";
    html += "</ul><a href='/'>Geri D&ouml;n</a></body></html>";
    return Microsoft.AspNetCore.Http.Results.Content(html, "text/html; charset=utf-8");
});

app.Run();