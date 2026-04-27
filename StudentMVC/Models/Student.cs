//2、下
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StudentMVC.Models
{
    [Table("Student")]  // 👈 强制对应数据库表名 Student
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "姓名不能为空")]
        [StringLength(50)]
        public string Name { get; set; } = "";

        [Range(1, 100, ErrorMessage = "年龄必须在1-100之间")]
        public int Age { get; set; }

        [StringLength(200)]
        public string Address { get; set; } = "";
    }
}
//2、上