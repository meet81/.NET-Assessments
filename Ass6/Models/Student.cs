using System.ComponentModel.DataAnnotations;

namespace Ass6.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Course is required")]
        [StringLength(50, ErrorMessage = "Course cannot exceed 50 characters")]
        public string Course { get; set; } = null!;
    }
}
