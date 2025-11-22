using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApp1.Models;

namespace WebApp1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var products = GetSampleProducts();
            return View(products);
        }

        public ActionResult Products(int? categoryId = null, string search = "")
        {
            var products = GetSampleProducts();

            if (categoryId.HasValue)
                products = products.Where(p => p.CategoryId == categoryId).ToList();

            if (!string.IsNullOrEmpty(search))
                products = products.Where(p => p.ProductName.Contains(search) || p.Description.Contains(search)).ToList();

            return View(products);
        }

        public ActionResult ProductDetail(int id)
        {
            var product = GetSampleProducts().FirstOrDefault(p => p.ProductId == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        public ActionResult Cart()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        public ActionResult Checkout()
        {
            return View();
        }

        public ActionResult Categories()
        {
            var categories = GetSampleCategories();
            return View(categories);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Về D&H - Nhà cung cấp công nghệ hàng đầu";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Liên hệ với chúng tôi";
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        public ActionResult Register()
        {
            return View();
        }

        public ActionResult Account()
        {
            return View();
        }

        public ActionResult Orders()
        {
            var orders = GetSampleOrders();
            return View(orders);
        }

        [HttpPost]
        public ActionResult Search(string q)
        {
            if (string.IsNullOrEmpty(q))
                return RedirectToAction("Products");

            var products = GetSampleProducts()
                .Where(p => p.ProductName.Contains(q) || p.Description.Contains(q))
                .ToList();

            return View("Products", products);
        }

        private List<Product> GetSampleProducts()
        {
            return new List<Product>
            {
                new Product 
                { 
                    ProductId = 1, 
                    ProductName = "Quantum Console X", 
                    CategoryId = 5,
                    Category = "Gaming",
                    Description = "Máy chơi game thế hệ mới với CPU 8 nhân, GPU mạnh mẽ và hỗ trợ 4K 120fps.", 
                    Price = 12500000m, 
                    Stock = 15,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuCx7nUaQdCOiZuFsThswGHqhzSpM43BgEcLutZQqbhrZGOinjdUFTFhM5ggzOmJ1QhuF_A1G4YHblCiari9fUIoxw47P4Ru4fxqDxGGDoWnp26xWvCcwsXBJKx_99UlQSF7ojHu61fUQsthxTAo45l05mmLG_ypS6osa2xycVvfYS6awAZW5xH0viZ_y4ccNu7h7VCMncdfU7UiYoQPNzU9qwe91CJSxWrCZdKKSId0A1a5HQH8nptn2BPv0xOgWz-xXp2hMaOXe9s",
                    Rating = 5,
                    CreatedDate = DateTime.Now.AddDays(-30)
                },
                new Product 
                { 
                    ProductId = 2, 
                    ProductName = "Aura Buds Pro", 
                    CategoryId = 3,
                    Category = "Âm thanh",
                    Description = "Tai nghe không dây cao cấp với chống ồn chủ động ANC, thời gian sử dụng 8 giờ.", 
                    Price = 6250000m, 
                    Stock = 42,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuANCvxp7XMVX4YsCzhlEla8dFdgP4XfFMr6iNxFJSN0isfuDXs9m2qpLCo9afkFkvR8FD1yYsIPVVtg62P18tPlrWTUCNbyBY3JhPxeeK1LXEDoKfzi06rOY_4pCIWood59f08xkiO11POTi29x9sK0dsxFn1ejuET24ip4R-m9KY86rdC-cieOUf3MGjzYAhcWiw9vh5QQhT6va7lkZAyPiShr9BpQnDi8oUx0UsA1ORWd-AUB-wp5MrbBTfDn5P68UHOB_fTLUow",
                    Rating = 5,
                    CreatedDate = DateTime.Now.AddDays(-20)
                },
                new Product 
                { 
                    ProductId = 3, 
                    ProductName = "Nova Phone 15", 
                    CategoryId = 1,
                    Category = "Điện thoại",
                    Description = "Điện thoại flagship với màn hình AMOLED 120Hz, camera 200MP, pin 5000mAh.", 
                    Price = 25000000m, 
                    Stock = 28,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuC5vtFPKi0OXp2YIDTOpq583VLZ_ObzI6QIIV0_8c7Ho1dIkzeHoEz77AmpxOEvseC0K3jFoeRCbzou377IU9-W4enpDCbFiN6Y9lSlgmMosddF5AdRvzDGpEu1lO0-1K_PqYT6dVViffIOebUSCogz3v_pLAnbbdUEBFweKXbMd93HTmLRNqSHgqBGKl8vywSFnXkCK3ZfdAPrLj9VoRFhH7e3FBrpHgn8cP09xOnzGeaJtmQ7ROiFaIFIB0jPo6f9dKwvQ0tbGSI",
                    Rating = 4,
                    CreatedDate = DateTime.Now.AddDays(-15)
                },
                new Product 
                { 
                    ProductId = 4, 
                    ProductName = "NebulaBook Pro", 
                    CategoryId = 2,
                    Category = "Máy tính",
                    Description = "Laptop cao cấp với CPU 13 thế hệ, GPU RTX 4090, RAM 32GB, SSD 1TB NVMe.", 
                    Price = 45000000m, 
                    Stock = 10,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuA_-gIFqymYzFZlz9Y9MSidZ-WweHzDhOQ-8ijPio-3efgTdzdRoNlypUVa6jL8S3MweF_Wf_vKPZdaSsGNLaBdg6aTmbMpLinZQfS7XB7FJLz0OOI1Tb39_s1JBMJ0GaqmcNRL-dhELoBsXM0A_m-J4JXQKHEa6ApZxeNHGdw6oEfUPaRTsnAcXnQ4YdSda0z2WCrosn3HO39uHalp2Ch_kn5dDc3jRFg0DwpVDzHDhSgLGJU9y6N6ALNmvBFF_F3K5a-OSedc0r8",
                    Rating = 5,
                    CreatedDate = DateTime.Now.AddDays(-25)
                },
                new Product 
                { 
                    ProductId = 5, 
                    ProductName = "Chronos Watch", 
                    CategoryId = 4,
                    Category = "Đồng hồ",
                    Description = "Đồng hồ thông minh với nhiều chức năng theo dõi sức khỏe, GPS, pin lâu 14 ngày.", 
                    Price = 8750000m, 
                    Stock = 35,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuA6la9rX7HNOoHsbbKuz9t91QRoBeSyji6_sLTF_UdcrgeBp7y4LL0BuCsaBlF_sPfEJINV_LtJJIm1gSQ2YzFBrvFDQkl3hZvvMBoqjvaY1dwGRBhhBdyUC2fXPEJzmb8PEK2X6saYbr8o4D6GGeuS6JRBgz10U55LcDDgdQXXNNf-g9pLfdFaq5w8OpIySwPVSm6gwXebQPEfI2UVdvFF3RsJCDBtFYp34Bz84JOTTiLFD7DyeimLTp5Yn0xx07-5iuO_QwCdI4s",
                    Rating = 5,
                    CreatedDate = DateTime.Now.AddDays(-5)
                },
                new Product 
                { 
                    ProductId = 6, 
                    ProductName = "Orion 4K Drone", 
                    CategoryId = 6,
                    Category = "Camera & Drone",
                    Description = "Drone chuyên nghiệp với camera 4K, thời gian bay 40 phút, tầm điều khiển 10km.", 
                    Price = 18000000m, 
                    Stock = 8,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuAnafa-zwyKaFF6pnedyuELfjF8y4UgClvytFCIac4yGCx5kkKYxaqAQJdEgG0ZusgSgji54jt26fvrsuHWS6oj4qvErheve8JMGlhi0HjmqiRKJABM9xUW3cXtI3O7ojfn7o21oRDi8r9bCL0lgq0GACsthW83Id-NiCi9I6q9CveYQ5jOm4kkt9NIFAbk6wqKjMQbzT7oiSMi3SRWV6KCBQX0qvcVCYlzm4BuO1nIC7HpIANmYMYkGW6GBAuexCTJB-6W1PW6Hvc",
                    Rating = 5,
                    CreatedDate = DateTime.Now.AddDays(-3)
                },
                new Product 
                { 
                    ProductId = 7, 
                    ProductName = "Visor VR 2", 
                    CategoryId = 5,
                    Category = "Gaming",
                    Description = "Kính VR độ phân giải cao 4K, dải nhìn 200 độ, độ trễ cực thấp 20ms.", 
                    Price = 15000000m, 
                    Stock = 12,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuB3hkwgoWYRO4kViM7oZMocpTVGqWvoCYnrOyPztd8fDLWFjzZGWbKYWL1sS16xFSyrZ3-jUVM_jBfu99TukU14Q649n0bzWZ4Kd_aKNeHAWxA8lOFo9DZfllQi5uXgbpZiMD2LU0OaaCIV9B0rUVazPYNBYJ5jOt6B6zIvfrZlIy0Yqa7-f2mBch2PsuMhrNqesx7Bf-Ma8IQmKH-ufJ1e-Hysb_dhFWwS_fIEnGl1mG7zOf5Y17UeVuVYACEU638RWd4xymMjvyM",
                    Rating = 4,
                    CreatedDate = DateTime.Now.AddDays(-8)
                },
                new Product 
                { 
                    ProductId = 8, 
                    ProductName = "Sphere Smart Speaker", 
                    CategoryId = 7,
                    Category = "Nhà thông minh",
                    Description = "Loa thông minh với âm thanh 360 độ, trợ lý giọng nói AI, kết nối Smart Home.", 
                    Price = 4500000m, 
                    Stock = 50,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuD8ywtsxzoIyRZWmN9q_Nl8W1FhiTaqCFJPZXfbwFWVvh7GgK3Kxnx4VKJ_Uyp-pl0gAMvGNK2HH61wSyKHor1pxY6Izc41S7ml4zBbGghzSDbT4bxMklJpPWWhNZLfkrEoTokcZau1COX8cJmixHEBFJB393AqhSqdVDbBmzSHWk1Zo09PCZ3UHZX1aec9pTXi-CqnajmQi0VegpAB2_8xdRNADeQmnjY96mi5cnS8ciste942Cuam9iXgaWHpu51-RyVBTMbWdnU",
                    Rating = 5,
                    CreatedDate = DateTime.Now.AddDays(-10)
                }
            };
        }

        private List<Category> GetSampleCategories()
        {
            return new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Điện thoại thông minh", Description = "Các điện thoại di động cao cấp" },
                new Category { CategoryId = 2, CategoryName = "Máy tính & Laptop", Description = "Máy tính xách tay và để bàn" },
                new Category { CategoryId = 3, CategoryName = "Thiết bị Âm thanh", Description = "Tai nghe, loa và các thiết bị âm thanh" },
                new Category { CategoryId = 4, CategoryName = "Đồng hồ thông minh", Description = "Smartwatch và thiết bị đeo thông minh" },
                new Category { CategoryId = 5, CategoryName = "Gaming Gear", Description = "Thiết bị chơi game chuyên nghiệp" },
                new Category { CategoryId = 6, CategoryName = "Máy ảnh & Drone", Description = "Máy ảnh, máy quay và drone" },
                new Category { CategoryId = 7, CategoryName = "Nhà thông minh", Description = "Các thiết bị IoT cho gia đình" },
                new Category { CategoryId = 8, CategoryName = "Phụ kiện công nghệ", Description = "Cáp, pin, bộ sạc và các phụ kiện khác" }
            };
        }

        private List<CartItem> GetCartItems()
        {
            return new List<CartItem>
            {
                new CartItem 
                { 
                    CartId = 1, 
                    ProductId = 3, 
                    ProductName = "Nova Phone 15", 
                    Quantity = 1, 
                    Price = 25000000m,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuC5vtFPKi0OXp2YIDTOpq583VLZ_ObzI6QIIV0_8c7Ho1dIkzeHoEz77AmpxOEvseC0K3jFoeRCbzou377IU9-W4enpDCbFiN6Y9lSlgmMosddF5AdRvzDGpEu1lO0-1K_PqYT6dVViffIOebUSCogz3v_pLAnbbdUEBFweKXbMd93HTmLRNqSHgqBGKl8vywSFnXkCK3ZfdAPrLj9VoRFhH7e3FBrpHgn8cP09xOnzGeaJtmQ7ROiFaIFIB0jPo6f9dKwvQ0tbGSI"
                },
                new CartItem 
                { 
                    CartId = 2, 
                    ProductId = 2, 
                    ProductName = "Aura Buds Pro", 
                    Quantity = 2, 
                    Price = 6250000m,
                    ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuANCvxp7XMVX4YsCzhlEla8dFdgP4XfFMr6iNxFJSN0isfuDXs9m2qpLCo9afkFkvR8FD1yYsIPVVtg62P18tPlrWTUCNbyBY3JhPxeeK1LXEDoKfzi06rOY_4pCIWood59f08xkiO11POTi29x9sK0dsxFn1ejuET24ip4R-m9KY86rdC-cieOUf3MGjzYAhcWiw9vh5QQhT6va7lkZAyPiShr9BpQnDi8oUx0UsA1ORWd-AUB-wp5MrbBTfDn5P68UHOB_fTLUow"
                }
            };
        }

        private List<Order> GetSampleOrders()
        {
            return new List<Order>
            {
                new Order
                {
                    OrderId = 1001,
                    UserId = 1,
                    OrderDate = DateTime.Now.AddDays(-10),
                    TotalAmount = 31250000f,
                    Status = "Đã giao",
                    OrderItems = new List<OrderItem>
                    {
                        new OrderItem { OrderItemId = 1, OrderId = 1001, ProductId = 3, Quantity = 1, Price = 25000000f },
                        new OrderItem { OrderItemId = 2, OrderId = 1001, ProductId = 2, Quantity = 1, Price = 6250000f }
                    }
                },
                new Order
                {
                    OrderId = 1002,
                    UserId = 1,
                    OrderDate = DateTime.Now.AddDays(-5),
                    TotalAmount = 12500000f,
                    Status = "Đang giao",
                    OrderItems = new List<OrderItem>
                    {
                        new OrderItem { OrderItemId = 3, OrderId = 1002, ProductId = 1, Quantity = 1, Price = 12500000f }
                    }
                }
            };
        }
    }
}