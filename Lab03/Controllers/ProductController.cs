using Lab03.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab03.Controllers
{
    public class ProductController : Controller
    {
        [HttpGet("san-pham", Name = "products")]
        public IActionResult Index(int? categoryId)
        {
            List<CategoryModel> categories = GetCategories();
            List<ProductModel> products = GetProducts();

            if (categoryId.HasValue)
            {
                products = products
                    .Where(product => product.CategoryId == categoryId.Value)
                    .ToList();
            }

            ViewBag.Categories = categories;
            ViewBag.CategoryId = categoryId;

            return View(products);
        }

        [HttpGet("san-pham/chi-tiet/{id}", Name = "product-detail")]
        public IActionResult Detail(int id)
        {
            ProductModel? product = GetProducts().FirstOrDefault(item => item.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            CategoryModel? category = GetCategories()
                .FirstOrDefault(item => item.Id == product.CategoryId);

            ViewBag.Category = category;

            return View(product);
        }

        private static List<CategoryModel> GetCategories()
        {
            return new List<CategoryModel>
            {
                new CategoryModel { Id = 1, Name = "Quần áo" },
                new CategoryModel { Id = 2, Name = "Túi xách" },
                new CategoryModel { Id = 3, Name = "Đồng hồ" },
                new CategoryModel { Id = 4, Name = "Ti vi" },
                new CategoryModel { Id = 5, Name = "Tủ lạnh" },
                new CategoryModel { Id = 6, Name = "Máy bơm" },
                new CategoryModel { Id = 7, Name = "Quạt điện" },
                new CategoryModel { Id = 8, Name = "Lò sưởi" }
            };
        }

        private static List<ProductModel> GetProducts()
        {
            return new List<ProductModel>
            {
                new ProductModel
                {
                    Id = 1,
                    Name = "Bộ đồ bơi cho trẻ em nam",
                    Image = "ava01.jpg",
                    Price = 500000,
                    SalePrice = 350000,
                    CategoryId = 1,
                    Description = "Bộ đồ bơi dành cho trẻ em nam, chất liệu thoải mái.",
                    Status = 1,
                    CreatedAt = new DateTime(2026, 8, 1)
                },
                new ProductModel
                {
                    Id = 2,
                    Name = "Bộ đồ bơi cho trẻ em nữ",
                    Image = "ava02.jpg",
                    Price = 500000,
                    SalePrice = 350000,
                    CategoryId = 1,
                    Description = "Bộ đồ bơi nhiều màu sắc dành cho trẻ em nữ.",
                    Status = 1,
                    CreatedAt = new DateTime(2026, 8, 2)
                },
                new ProductModel
                {
                    Id = 3,
                    Name = "Bộ đồ bơi cho trẻ em từ 3-5 tuổi",
                    Image = "ava03.jpg",
                    Price = 500000,
                    SalePrice = 350000,
                    CategoryId = 1,
                    Description = "Bộ đồ bơi phù hợp cho trẻ em từ 3 đến 5 tuổi.",
                    Status = 1,
                    CreatedAt = new DateTime(2026, 8, 3)
                },
                new ProductModel
                {
                    Id = 4,
                    Name = "Bộ đồ bơi cho trẻ em đội hai người",
                    Image = "ava04.jpg",
                    Price = 500000,
                    SalePrice = 350000,
                    CategoryId = 1,
                    Description = "Bộ đồ bơi trẻ em thiết kế năng động.",
                    Status = 1,
                    CreatedAt = new DateTime(2026, 8, 4)
                },
                new ProductModel
                {
                    Id = 5,
                    Name = "Túi thời trang mẫu mới 2021",
                    Image = "ava05.jpg",
                    Price = 500000,
                    SalePrice = 350000,
                    CategoryId = 2,
                    Description = "Túi thời trang phong cách hiện đại, tiện dụng.",
                    Status = 1,
                    CreatedAt = new DateTime(2026, 8, 5)
                },
                new ProductModel
                {
                    Id = 6,
                    Name = "Túi thời trang da cá sấu",
                    Image = "ava06.jpg",
                    Price = 500000,
                    SalePrice = 350000,
                    CategoryId = 2,
                    Description = "Túi thời trang sang trọng, thiết kế cao cấp.",
                    Status = 1,
                    CreatedAt = new DateTime(2026, 8, 6)
                }
            };
        }
    }
}
