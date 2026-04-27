using Microsoft.AspNetCore.Mvc;
using StudentMVC.Models;
namespace StudentMVC.Controllers
{
    public class UserController : Controller
    {
        private readonly StudentDbContext _context;

        public UserController(StudentDbContext context)
        {
            _context = context;
        }

        // 登录页面
        public IActionResult Login()
        {
            return View();
        }

        // 登录提交
        [HttpPost]
        public IActionResult Login(User user)
        {
            var loginUser = _context.Users
                .FirstOrDefault(u => u.Username == user.Username
                                  && u.Password == user.Password);

            if (loginUser != null)
            {
                // 登录成功，存 Session
                HttpContext.Session.SetString("LoginUser", loginUser.Username);
                return RedirectToAction("Index", "Students");
            }

            ViewBag.Msg = "账号或密码错误";
            return View();
        }

        // 退出登录
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // 显示注册页面
        public IActionResult Register()
        {
            return View();
        }

        // 提交注册
        [HttpPost]
        public IActionResult Register(User user)
        {
            // 判断账号是否已存在
            var exists = _context.Users.Any(u => u.Username == user.Username);
            if (exists)
            {
                ViewBag.Msg = "账号已存在";
                return View();
            }

            // 新增用户
            _context.Users.Add(user);
            _context.SaveChanges();

            // 注册成功，跳去登录
            return RedirectToAction("Login");
        }

        // 显示修改密码页面
        public IActionResult ChangePassword()
        {
            return View();
        }

        // 提交修改密码
        [HttpPost]
        public IActionResult ChangePassword(string oldPwd, string newPwd)
        {
            // 获取当前登录账号
            var username = HttpContext.Session.GetString("LoginUser");
            var user = _context.Users.First(u => u.Username == username);

            // 验证旧密码是否正确
            if (user.Password != oldPwd)
            {
                ViewBag.Msg = "旧密码不正确";
                return View();
            }

            // 修改密码
            user.Password = newPwd;
            _context.SaveChanges();

            ViewBag.Msg = "密码修改成功，请重新登录";
            HttpContext.Session.Clear(); // 退出登录
            return View();
        }
    }
}
