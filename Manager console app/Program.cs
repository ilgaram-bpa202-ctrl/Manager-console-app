using Manager_console_app;

class Program
{
    static void Main()
    {
        Manager<Product> productManager = new Manager<Product>();

        productManager.Add(new Product { Id = 1, Name = "Laptop", Price = 2500 });
        productManager.Add(new Product { Id = 2, Name = "Mouse", Price = 45 });
        productManager.Add(new Product { Id = 1, Name = "Monitor", Price = 600 }); // Təkrarlanan ID

        Console.WriteLine("Bütün məhsullar:");
        foreach (var p in productManager.GetAll())
        {
            Console.WriteLine($"ID: {p.Id}, Ad: {p.Name}, Qiymət: {p.Price} AZN");
        }

        productManager.Update(new Product { Id = 2, Name = "Wireless Mouse", Price = 60 });

        var found = productManager.GetById(2);
        if (found != null)
            Console.WriteLine($"Tapıldı: {found.Name} - {found.Price} AZN");

        productManager.Remove(1);
        productManager.Remove(5); 
        Console.WriteLine("Yenilənmiş məhsul siyahısı:");
        foreach (var p in productManager.GetAll())
        {
            Console.WriteLine($"ID: {p.Id}, Ad: {p.Name}, Qiymət: {p.Price} AZN");
        }
    }
}