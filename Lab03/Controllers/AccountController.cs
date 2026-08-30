using Lab03.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab03.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            List<AccountModel> accounts = new List<AccountModel>
            {
                new AccountModel
                {
                    Id = 1,
                    Name = "Nguyễn Văn An",
                    Email = "an.nguyen@example.com",
                    Phone = "0901234567",
                    Address = "123 Đường Cầu Giấy, Hà Nội",
                    Bio = "Lập trình viên đam mê công nghệ .NET và AI.",
                    Gender = 1,
                    BirthDay = new DateTime(1998, 5, 15)
                },
                new AccountModel
                {
                    Id = 2,
                    Name = "Trần Thị Mai",
                    Email = "mai.tran@example.com",
                    Phone = "0987654321",
                    Address = "456 Đường Lê Duẩn, Quận 1, TP. Hồ Chí Minh",
                    Bio = "Chuyên viên thiết kế UI/UX và yêu mèo.",
                    Gender = 2,
                    BirthDay = new DateTime(2000, 11, 20)
                },
                new AccountModel
                {
                    Id = 3,
                    Name = "Lê Hoàng Nam",
                    Email = "nam.le@example.com",
                    Phone = "0912348899",
                    Address = "789 Đường Nguyễn Văn Linh, Đà Nẵng",
                    Bio = "Product Manager, thích du lịch và chạy bộ.",
                    Gender = 1,
                    BirthDay = new DateTime(1995, 3, 8)
                }
            };

            return View(accounts);
        }
        [Route("Ho-so-cua-toi",Name ="profile")]
        public IActionResult Profile()
        {
            AccountModel account = new AccountModel
            {
                Id = 1,
                Name = "Hoàng Anh",
                Email = "anh@gmail.com",
                Phone = "0986456789",
                Address = "Hà Nội",
                Gender = 1,
                Bio = "My name is small",
                BirthDay = new DateTime(1998, 7, 15)
            };

            ViewBag.Account = account;

            return View();
        }
    }
}