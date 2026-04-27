//3、下
using Microsoft.EntityFrameworkCore;
namespace StudentMVC.Models
{
    public class StudentDbContext : DbContext
    {
        // 构造函数，注入配置
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }

        // 对应 Student 表，通过这个属性操作数据
        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
//3、上