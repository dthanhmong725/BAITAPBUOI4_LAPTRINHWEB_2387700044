using Microsoft.AspNetCore.Mvc;
using BAI4.Models;

namespace BAI4.Controllers
{
    public class RegisterController : Controller
    {
        // Danh sách người dùng tạm thời (thay thế database)
        private static List<User> _users = new List<User>();

        // GET: /Register hoặc /Register/Index
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Register/Index
        [HttpPost]
        public IActionResult Index(User user)
        {
            // Kiểm tra ModelState.IsValid
            // Nếu hợp lệ, kiểm tra trùng lặp và chuyển đến trang thành công
            // Nếu không hợp lệ, chuyển đến trang lỗi với thông báo
            if (ModelState.IsValid)
            {
                // Kiểm tra tên đăng nhập đã tồn tại chưa
                var existingUser = _users.FirstOrDefault(u => 
                    u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase));
                
                if (existingUser != null)
                {
                    ViewBag.ErrorMessage = "Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.";
                    ViewBag.ErrorDetails = new List<string> { "Tên đăng nhập đã được sử dụng" };
                    return View("Error", user);
                }

                // Kiểm tra email đã tồn tại chưa
                var existingEmail = _users.FirstOrDefault(u => 
                    u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase));
                
                if (existingEmail != null)
                {
                    ViewBag.ErrorMessage = "Email đã được đăng ký. Vui lòng sử dụng email khác.";
                    ViewBag.ErrorDetails = new List<string> { "Email đã được sử dụng bởi tài khoản khác" };
                    return View("Error", user);
                }

                // Xử lý đăng ký ở đây (lưu database, gửi email, etc.)
                _users.Add(user);

                // Truyền thông tin user sang trang thành công
                ViewBag.Username = user.Username;
                ViewBag.Email = user.Email;
                
                // Chuyển đến trang thành công
                return View("Success");
            }

            // Trả về trang lỗi với thông báo validation
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            ViewBag.ErrorMessage = "Thông tin đăng ký không hợp lệ. Vui lòng kiểm tra lại.";
            ViewBag.ErrorDetails = errors;
            
            return View("Error", user);
        }

        // Action để xem danh sách user (debug)
        public IActionResult GetAllUsers()
        {
            return Json(_users);
        }
    }
}
