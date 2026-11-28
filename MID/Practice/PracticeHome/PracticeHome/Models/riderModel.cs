using System.ComponentModel.DataAnnotations;

namespace PracticeHome.Models
{
    public class riderModel
    {
        [Required(ErrorMessage = "Please enter the rider's name.")]
        public string RiderName { get; set; }

        [Required(ErrorMessage = "Please enter the riders id.")]
        [Range(1, 1000, ErrorMessage = "Please enter a valid rider id.")]
        public int RiderId { get; set; }

        [Range(10, 30, ErrorMessage = "Please enter a valid number of working days.")]
        public int TotalWorkingDays { get; set; } 
        [Range(1, 100, ErrorMessage = "Please enter at least one ride completed.")]
        public int TotalRidesCompleted { get; set; }
        
        [Range(1, 1000, ErrorMessage = "Please enter a valid total distance completed.")]
        public double TotalDistanceCompleted { get; set; }
    }
}
