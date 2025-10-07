using System.ComponentModel.DataAnnotations;

namespace WEB_API_Student_CURD.Models
{
    public class Student
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Course { get; set; }
    }
}
