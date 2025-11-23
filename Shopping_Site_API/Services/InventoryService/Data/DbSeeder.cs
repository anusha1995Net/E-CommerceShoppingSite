using InventoryService.Models;

namespace InventoryService.Data;

public static class DbSeeder
{
    public static void SeedData(InventoryDbContext context)
    {
        if (context.Products.Any())
        {
            return; // Database already seeded
        }

        var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Title = "Fjallraven - Foldsack No. 1 Backpack, Fits 15 Laptops",
                Price = 109.95m,
                Description = "Your perfect pack for everyday use and walks in the forest. Stash your laptop (up to 15 inches) in the padded sleeve, your everyday",
                Category = "men's clothing",
                Image = "https://fakestoreapi.com/img/81fPKd-2AYL._AC_SL1500_.jpg",
                Stock = 120,
                Rating = new ProductRating { Rate = 3.9, Count = 120 }
            },
            new Product
            {
                Id = 2,
                Title = "Mens Casual Premium Slim Fit T-Shirts",
                Price = 22.30m,
                Description = "Slim-fitting style, contrast raglan long sleeve, three-button henley placket, light weight & soft fabric for breathable and comfortable wearing.",
                Category = "men's clothing",
                Image = "https://fakestoreapi.com/img/71-3HjGNDUL._AC_SY879._SX._UX._SY._UY_.jpg",
                Stock = 259,
                Rating = new ProductRating { Rate = 4.1, Count = 259 }
            },
            new Product
            {
                Id = 3,
                Title = "Mens Cotton Jacket",
                Price = 55.99m,
                Description = "Great outerwear jackets for Spring/Autumn/Winter, suitable for many occasions, such as working, hiking, camping, mountain/rock climbing, cycling, traveling or other outdoors.",
                Category = "men's clothing",
                Image = "https://fakestoreapi.com/img/71li-ujtlUL._AC_UX679_.jpg",
                Stock = 500,
                Rating = new ProductRating { Rate = 4.7, Count = 500 }
            },
            new Product
            {
                Id = 4,
                Title = "Mens Casual Slim Fit",
                Price = 15.99m,
                Description = "The color could be slightly different between on the screen and in practice. Please note that body builds vary by person, therefore, detailed size information should be reviewed below on the product description.",
                Category = "men's clothing",
                Image = "https://fakestoreapi.com/img/71YXzeOuslL._AC_UY879_.jpg",
                Stock = 430,
                Rating = new ProductRating { Rate = 2.1, Count = 430 }
            },
            new Product
            {
                Id = 5,
                Title = "John Hardy Women's Legends Naga Gold & Silver Dragon Station Chain Bracelet",
                Price = 695.00m,
                Description = "From our Legends Collection, the Naga was inspired by the mythical water dragon that protects the ocean's pearl. Wear facing inward to be bestowed with love and abundance, or outward for protection.",
                Category = "jewelery",
                Image = "https://fakestoreapi.com/img/71pWzhdJNwL._AC_UL640_QL65_ML3_.jpg",
                Stock = 400,
                Rating = new ProductRating { Rate = 4.6, Count = 400 }
            },
            new Product
            {
                Id = 6,
                Title = "Solid Gold Petite Micropave",
                Price = 168.00m,
                Description = "Satisfaction Guaranteed. Return or exchange any order within 30 days. Designed and sold by Hafeez Center in the United States.",
                Category = "jewelery",
                Image = "https://fakestoreapi.com/img/61sbMiUnoGL._AC_UL640_QL65_ML3_.jpg",
                Stock = 70,
                Rating = new ProductRating { Rate = 3.9, Count = 70 }
            },
            new Product
            {
                Id = 7,
                Title = "White Gold Plated Princess",
                Price = 9.99m,
                Description = "Classic Created Wedding Engagement Solitaire Diamond Promise Ring for Her. Gifts to spoil your love more for Engagement, Wedding, Anniversary, Valentine's Day...",
                Category = "jewelery",
                Image = "https://fakestoreapi.com/img/71YAIFU48IL._AC_UL640_QL65_ML3_.jpg",
                Stock = 400,
                Rating = new ProductRating { Rate = 3.0, Count = 400 }
            },
            new Product
            {
                Id = 8,
                Title = "Pierced Owl Rose Gold Plated Stainless Steel Double",
                Price = 10.99m,
                Description = "Rose Gold Plated Double Flared Tunnel Plug Earrings. Made of 316L Stainless Steel",
                Category = "jewelery",
                Image = "https://fakestoreapi.com/img/51UDEzMJVpL._AC_UL640_QL65_ML3_.jpg",
                Stock = 100,
                Rating = new ProductRating { Rate = 1.9, Count = 100 }
            },
            new Product
            {
                Id = 9,
                Title = "WD 2TB Elements Portable External Hard Drive - USB 3.0",
                Price = 64.00m,
                Description = "USB 3.0 and USB 2.0 Compatibility Fast data transfers Improve PC Performance High Capacity; Compatibility Formatted NTFS for Windows 10, Windows 8.1, Windows 7; Reformatting may be required for other operating systems; Compatibility may vary depending on user's hardware configuration and operating system",
                Category = "electronics",
                Image = "https://fakestoreapi.com/img/61IBBVJvSDL._AC_SY879_.jpg",
                Stock = 203,
                Rating = new ProductRating { Rate = 3.3, Count = 203 }
            },
            new Product
            {
                Id = 10,
                Title = "SanDisk SSD PLUS 1TB Internal SSD - SATA III 6 Gb/s",
                Price = 109.00m,
                Description = "Easy upgrade for faster boot up, shutdown, application load and response (As compared to 5400 RPM SATA 2.5\" hard drive; Based on published specifications and internal benchmarking tests using PCMark vantage scores)",
                Category = "electronics",
                Image = "https://fakestoreapi.com/img/61U7T1koQqL._AC_SX679_.jpg",
                Stock = 470,
                Rating = new ProductRating { Rate = 2.9, Count = 470 }
            }
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}
