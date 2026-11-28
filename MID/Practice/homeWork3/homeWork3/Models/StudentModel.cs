using homeWork3.Attribute;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace homeWork3.Models
{
    public class StudentModel
    {
        [Required (ErrorMessage ="Please Enter Your Name")]
        [DisplayName("Full Name")]
        public string name { get; set; }
        
        
        [Range(18,60, ErrorMessage ="Age Should be Between 18 & 60")]
        [DisplayName("Age")]
        public int age { get; set; }
       
        [DisplayName("Email Address")]
        public string mail { get; set; }

        [DisplayName("Password")]

        public string pass { get; set; }
        [DisplayName("Gender")]
        public string gender { get; set; }
        [DisplayName("Date Of Birth")]
        [GenderBased]
        public DateTime DateOfBirth {  get; set; }




    }
}
