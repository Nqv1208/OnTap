using OnTap;

public class Program
{
    public static void Main(string[] args)
    {
        
        List<Product> products = new List<Product>
        {
            new Product(1, "Laptop", 999.99m, "Electronics"),
            new Product(2, "Smartphone", 499.99m, "Electronics"),
            new Product(3, "Table", 199.99m, "Furniture"),
            new Product(4, "Chair", 89.99m, "Furniture"),
            new Product(5, "Headphones", 199.99m, "Electronics"),
            new Product(6, "Monitor", 299.99m, "Electronics"),
        };

        // 1. Lấy tất cả sản phẩm có giá lớn hơn 500
        var prices = products.Where(p => p.Price > 500);
        foreach (var price in prices)
        {
            Console.WriteLine(price.Name);
        }

        // 2. Laays sa
        var priceDescending = products.OrderByDescending(p => p.Price);
        foreach (var price in priceDescending)
        {
            Console.WriteLine(price.Name);
        }

        // 3. Lấy 3 sản phẩm rẻ nhất
        var priceAscending = products.OrderBy(p => p.Price).Take(3);
        foreach (var price in priceAscending)       
        {
            Console.WriteLine(price.Name);
        }

        // 4. Tìm kiếm và hiển thị các mặt hàng theo tên nhập vào
        Console.Write("Nhập tên sản phẩm cần tìm:");
        string? searchName = Console.ReadLine();

        var searchResults = products.Where(p => p.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase));
        foreach (var product in searchResults)       
        {
            Console.WriteLine(product.Name + " - " + product.Price + " - " + product.Category);
        }

        // Bài 4: Tính tổng giá trị của tất cả sản phẩm trong danh sách và giá trung bình
        decimal totalValue = products.Sum(p => p.Price);
        decimal averagePrice = products.Average(p => p.Price);
        Console.WriteLine("Tổng giá trị của tất cả sản phẩm: " + totalValue);
        Console.WriteLine("Giá trung bình của sản phẩm: " + averagePrice.ToString("F2"));
    }
}