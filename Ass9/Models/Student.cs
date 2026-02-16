using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ass9.Models
{
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // ← stop auto-increment
        public int Id { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
    }
}
