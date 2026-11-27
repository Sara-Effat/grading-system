using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradingSystem.BLL.Dtos
{
    public class SaveStudentDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        [RegularExpression(@"^[\p{L}\p{M} .'\-]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; } = string.Empty;
      

        [Required(ErrorMessage = "National ID is required")]
        [RegularExpression(@"^[0-9]{14}$", ErrorMessage = "National ID must be exactly 14 digits")]
        public string NationalId { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Academic year is required")]
        public int AcademicYearId { get; set; }
    }
}
