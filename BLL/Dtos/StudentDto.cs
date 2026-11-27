using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradingSystem.BLL.Dtos
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public int AcademicYearId { get; set; }
        public string AcademicYear { get; set; } = string.Empty;
        public string? Grade { get; set; }   // null لو الطالب لسه معندوش درجات
    }
}
