using Microsoft.EntityFrameworkCore;

Console.WriteLine("Proyecto LINQ funcionando correctamente 🚀");

using var db = new AppDbContext();

db.Database.EnsureCreated();

/* ------------------------------
   INSERTAR DATOS SOLO UNA VEZ
   ------------------------------ */

if (!db.Categories.Any())
{
    var c1 = new Category { Name = "Electrónica" };
    var c2 = new Category { Name = "Ropa" };
    var c3 = new Category { Name = "Hogar" };

    db.Categories.AddRange(c1, c2, c3);

    db.Products.AddRange(
        new Product { Name = "Laptop", Price = 850, Stock = 10, Category = c1 },
        new Product { Name = "Mouse", Price = 15, Stock = 120, Category = c1 },
        new Product { Name = "Camisa", Price = 20.5m, Stock = 40, Category = c2 },
        new Product { Name = "Pantalón", Price = 32, Stock = 15, Category = c2 },
        new Product { Name = "Sofá", Price = 300, Stock = 5, Category = c3 }
    );

    db.SaveChanges();

    Console.WriteLine("Datos iniciales insertados.");
}

/* -------------------------
   CONSULTA 1: Precio > 50
   ------------------------- */
var q1 = await db.Products
    .Where(p => p.Price > 50)
    .ToListAsync();

Console.WriteLine("\nProductos con precio > 50:");
foreach (var p in q1)
    Console.WriteLine($"{p.Name} - ${p.Price}");

/* --------------------------------
   CONSULTA 2: Productos + Categoría
   -------------------------------- */
var q2 = await db.Products
    .Include(p => p.Category)
    .Select(p => new
    {
        p.Name,
        Categoria = p.Category!.Name
    })
    .ToListAsync();

Console.WriteLine("\nProductos con su categoría:");
foreach (var p in q2)
    Console.WriteLine($"{p.Name} → {p.Categoria}");

/* ---------------------------
   CONSULTA 3: Agrupación
   --------------------------- */
var q3 = await db.Products
    .GroupBy(p => p.CategoryId)
    .Select(g => new
    {
        Categoria = g.Key,
        Total = g.Count()
    })
    .ToListAsync();

Console.WriteLine("\nCantidad de productos por categoría:");
foreach (var c in q3)
    Console.WriteLine($"Categoría {c.Categoria} → {c.Total} productos");

/* ---------------------------
   CONSULTA 4: Paginación
   --------------------------- */

int page = 1;
int pageSize = 3;

var q4 = await db.Products
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .ToListAsync();

Console.WriteLine("\nPágina 1 de productos:");
foreach (var p in q4)
    Console.WriteLine(p.Name);
