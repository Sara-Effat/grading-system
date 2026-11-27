using GradingSystem.BLL.Dtos;
using GradingSystem.BLL.Exceptions;
using GradingSystem.BLL.Interfaces;
using GradingSystem.DAL.Data;
using GradingSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GradingSystem.BLL.Services;

public class GradeService : IGradeService
{
    private readonly AppDbContext _db;

    public GradeService(AppDbContext db) => _db = db;

    public async Task<GradingPageDto> GetBySubjectAsync(int subjectId)
    {
        var subject = await _db.Subjects.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == subjectId)
            ?? throw new NotFoundException("Subject not found");

        var data = await _db.Students
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .Select(s => new
            {
                s.Id,
                s.Name,
                Year = s.AcademicYear.Name,
                Mark = s.Grades
                    .Where(g => g.SubjectId == subjectId)
                    .Select(g => new { g.Term1, g.Term2 })
                    .FirstOrDefault()
            })
            .ToListAsync();

        var rows = data.Select(d => ToRow(d.Id, d.Name, d.Year,
            d.Mark?.Term1, d.Mark?.Term2)).ToList();

        var graded = rows.Where(r => r.Total.HasValue).ToList();
        var succeeded = graded.Count(r =>
            GradeCalculator.IsPassed(r.Total!.Value, GradeCalculator.MaxSubjectTotal));

        return new GradingPageDto
        {
            SubjectId = subject.Id,
            SubjectName = subject.Name,
            Rows = rows,
            SucceededCount = succeeded,
            FailedCount = graded.Count - succeeded
        };
    }

    public async Task<GradingRowDto> SaveAsync(SaveGradeDto dto)
    {
        if (dto.Term1 < 0 || dto.Term1 > GradeCalculator.MaxTermMark ||
            dto.Term2 < 0 || dto.Term2 > GradeCalculator.MaxTermMark)
        {
            throw new BadRequestException(
                $"Each term mark must be between 0 and {GradeCalculator.MaxTermMark}");
        }

        if (!GradeCalculator.HasValidPrecision(dto.Term1) ||
            !GradeCalculator.HasValidPrecision(dto.Term2))
        {
            throw new BadRequestException(
                $"Marks can have at most {GradeCalculator.MaxDecimalPlaces} decimal places");
        }

        var student = await _db.Students
            .Include(s => s.AcademicYear)
            .FirstOrDefaultAsync(s => s.Id == dto.StudentId)
            ?? throw new NotFoundException("Student not found");

        var subjectExists = await _db.Subjects.AnyAsync(s => s.Id == dto.SubjectId);
        if (!subjectExists) throw new NotFoundException("Subject not found");

        var grade = await _db.StudentGrades
            .FirstOrDefaultAsync(g => g.StudentId == dto.StudentId && g.SubjectId == dto.SubjectId);

        if (grade is null)
        {
            grade = new StudentGrade
            {
                StudentId = dto.StudentId,
                SubjectId = dto.SubjectId
            };
            _db.StudentGrades.Add(grade);
        }

        grade.Term1 = dto.Term1;
        grade.Term2 = dto.Term2;

        await _db.SaveChangesAsync();

        return ToRow(student.Id, student.Name, student.AcademicYear.Name, grade.Term1, grade.Term2);
    }

    private static GradingRowDto ToRow(int id, string name, string year, decimal? term1, decimal? term2)
    {
        decimal? total = (term1.HasValue || term2.HasValue)
            ? (term1 ?? 0) + (term2 ?? 0)
            : null;

        return new GradingRowDto
        {
            StudentId = id,
            StudentName = name,
            AcademicYear = year,
            Term1 = term1,
            Term2 = term2,
            Total = total,
            Grade = total.HasValue
                ? GradeCalculator.GetGrade(total.Value, GradeCalculator.MaxSubjectTotal)
                : null
        };
    }
}