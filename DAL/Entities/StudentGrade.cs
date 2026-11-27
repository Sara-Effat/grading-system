namespace GradingSystem.DAL.Entities;

public class StudentGrade
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
    public decimal Term1 { get; set; }   // 0.0 - 30
    public decimal Term2 { get; set; }   // 0 - 30
}