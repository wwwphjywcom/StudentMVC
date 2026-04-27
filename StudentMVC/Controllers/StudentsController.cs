using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
//6、下
using Microsoft.EntityFrameworkCore;
using StudentMVC.Common;
using StudentMVC.Models;
//6、上

namespace StudentMVC.Controllers
{
    public class StudentsController : Controller
    {

        // 5、下 注入数据库上下文
        private readonly StudentDbContext _context;

        public StudentsController(StudentDbContext context)
        {
            _context = context;
        }
        //5、上

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = HttpContext.Session.GetString("LoginUser");
            if (string.IsNullOrEmpty(user))
            {
                context.Result = RedirectToAction("Login", "User");
            }
        }

        // GET: Students
        //22\7、下 修改
        // 学生列表 + 搜索功能
        public async Task<IActionResult> Index(string searchString, int pageIndex = 1, int pageSize = 5)
        {
            // (1. 获取所有学生
            var students = from s in _context.Students
                           select s;

            // (2. 如果搜索框有内容，就过滤（姓名 / 地址 包含关键词）
            if (!string.IsNullOrEmpty(searchString))
            {
                students = students.Where(s => s.Name.Contains(searchString)
                                            || s.Address.Contains(searchString));
            }
            // 3. 分页处理
            var data = await PageList<Student>.CreateAsync(students, pageIndex, pageSize);

            // 把搜索关键词传回页面，保持搜索状态
            ViewData["Search"] = searchString;
            // (3. 传给页面
            return View(data);
        }
        //22\7、上 修改

        // 10. 下 显示【新增学生】表单
        public IActionResult Create()
        {
            return View();
        }
        //10、上
        // 11、下 接收表单数据，保存到数据库
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);  // 添加到内存
                _context.SaveChanges();         // 真正保存进数据库

                return RedirectToAction("Index"); // 跳回列表
            }

            return View(student);
        }
        //11、上

        // 14下 显示编辑表单（根据Id查学生）
        public IActionResult Edit(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        //14上

        // 15下 提交修改，保存到数据库
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Update(student);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        //15上

        // 18、下 根据ID查询学生，显示确认删除页面
        public IActionResult Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        //18上

        // 19下 执行删除操作
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        //19上

    }
}
