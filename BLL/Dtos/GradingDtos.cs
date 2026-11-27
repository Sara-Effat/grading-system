using System.ComponentModel.DataAnnotations;
using GradingSystem.BLL.Services;

namespace GradingSystem.BLL.Dtos;

public class GradingRowDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public decimal? Term1 { get; set; }     // null = لسه متدخلتش
    public decimal? Term2 { get; set; }
    public decimal? Total { get; set; }
    public string? Grade { get; set; }
}

public class GradingPageDto
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public List<GradingRowDto> Rows { get; set; } = new();
    public int SucceededCount { get; set; }
    public int FailedCount { get; set; }
}

public class SaveGradeDto
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int SubjectId { get; set; }

    [Range(0.0, GradeCalculator.MaxTermMarkDouble, ErrorMessage = "Term 1 mark must be between 0 and 30")]
    public decimal Term1 { get; set; }

    [Range(0.0, GradeCalculator.MaxTermMarkDouble, ErrorMessage = "Term 2 mark must be between 0 and 30")]
    public decimal Term2 { get; set; }
}