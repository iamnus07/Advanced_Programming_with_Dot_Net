using CodeFirst.Student.Entity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirst.Student
{
    public class Student
    {

        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        
        [Required]
        [StringLength(250)]
        public string Name { get; set; }

        public int DepartmentId { get; set; }

        public double   cgpa { get; set; }

        [ForeignKey("DepartmentId")]
        public virtual Department Department { get; set; }

    }
}
