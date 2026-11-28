using homeWork3.Models;
using System.ComponentModel.DataAnnotations;

namespace homeWork3.Attribute
{
    public class GenderBasedAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext context)
        {
            if(value is DateTime dob)
            {
                var age = (DateTime.Now - dob).TotalDays / 365;
                var modelData = (StudentModel)context.ObjectInstance;

                if(modelData.gender == "Male" && age < 21)
                {
                    return new ValidationResult("Min 21");
                }

                if (modelData.gender == "Female" && age < 18)
                {
                    return new ValidationResult("Min 18");
                }
            }

            else
            {
                return new ValidationResult("Invalid Data Format");
            }
                return ValidationResult.Success;
        }
    }
}
