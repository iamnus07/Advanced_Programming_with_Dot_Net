using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CodeFirst.Student.Entity

{
    [Table("Department")]
    public class Department
    {
        
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [StringLength(250)]
        public string Title { get; set; }

        public int CourseCount { get; set; }

        public virtual List<Student>Students{ get; set; }



    }
}
