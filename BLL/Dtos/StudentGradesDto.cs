namespace GradingSystem.BLL.Dtos;

public class StudentGradesDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public List<SubjectGradeDto> Subjects { get; set; } = new();
    public decimal TotalMarks { get; set; }
    public int MaxMarks { get; set; }
    public string? OverallGrade { get; set; }
}

public class SubjectGradeDto
{
    public string Subject { get; set; } = string.Empty;
    public decimal Term1 { get; set; }
    public decimal Term2 { get; set; }
    public decimal Total { get; set; }
    public string Grade { get; set; } = string.Empty;
}