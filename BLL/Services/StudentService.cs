using GradingSystem.BLL.Dtos;
using GradingSystem.BLL.Exceptions;
using GradingSystem.BLL.Interfaces;
using GradingSystem.DAL.Data;
using GradingSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GradingSystem.BLL.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _db;

    public StudentService(AppDbContext db) => _db = db;

    public async Task<List<StudentDto>> GetAllAsync(string? search)
    {
        var students = await _db.Students
            .AsNoTracking()
            .Include(s => s.AcademicYear)
            .Include(s => s.Grades)
            .OrderBy(s => s.Id)
            .ToListAsync();

        var result = students.Select(ToDto).ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            result = result.Where(s =>
                s.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.NationalId.Contains(term) ||
                s.AcademicYear.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(s.Grade, term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return result;
    }

    public async Task<StudentDto> GetByIdAsync(int id)
    {
        var student = await _db.Students
            .AsNoTracking()
            .Include(s => s.AcademicYear)
            .Include(s => s.Grades)
            .FirstOrDefaultAsync(s => s.Id == id)
            ?? throw new NotFoundException("Student not found");

        return ToDto(student);
    }

    public async Task<StudentDto> CreateAsync(SaveStudentDto dto)
    {
        await EnsureAcademicYearExistsAsync(dto.AcademicYearId);
        await EnsureNationalIdUniqueAsync(dto.NationalId, null);

        var student = new Student
        {
            Name = dto.Name.Trim(),
            NationalId = dto.NationalId,
            AcademicYearId = dto.AcademicYearId
        };

        _db.Students.Add(student);
        await SaveStudentAsync();

        return await GetByIdAsync(student.Id);
    }

    public async Task<StudentDto> UpdateAsync(int id, SaveStudentDto dto)
    {
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id)
            ?? throw new NotFoundException("Student not found");

        await EnsureAcademicYearExistsAsync(dto.AcademicYearId);
        await EnsureNationalIdUniqueAsync(dto.NationalId, id);

        student.Name = dto.Name.Trim();
        student.NationalId = dto.NationalId;
        student.AcademicYearId = dto.AcademicYearId;

        await _db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id)
            ?? throw new NotFoundException("Student not found");

        _db.Students.Remove(student);   // درجاته بتتحذف تلقائي (Cascade)
        await _db.SaveChangesAsync();
    }

    public async Task<StudentGradesDto> GetGradesAsync(int id)
    {
        var student = await _db.Students
            .AsNoTracking()
            .Include(s => s.AcademicYear)
            .Include(s => s.Grades).ThenInclude(g => g.Subject)
            .FirstOrDefaultAsync(s => s.Id == id)
            ?? throw new NotFoundException("Student not found");

        var subjects = student.Grades
            .OrderBy(g => g.Subject.Name)
            .Select(g =>
            {
                var total = g.Term1 + g.Term2;
                return new SubjectGradeDto
                {
                    Subject = g.Subject.Name,
                    Term1 = g.Term1,
                    Term2 = g.Term2,
                    Total = total,
                    Grade = GradeCalculator.GetGrade(total, GradeCalculator.MaxSubjectTotal)
                };
            })
            .ToList();

        var totalMarks = subjects.Sum(s => s.Total);
        var maxMarks = subjects.Count * GradeCalculator.MaxSubjectTotal;

        return new StudentGradesDto
        {
            StudentId = student.Id,
            StudentName = student.Name,
            AcademicYear = student.AcademicYear.Name,
            Subjects = subjects,
            TotalMarks = totalMarks,
            MaxMarks = maxMarks,
            OverallGrade = subjects.Count == 0
                ? null
                : GradeCalculator.GetGrade(totalMarks, maxMarks)
        };
    }

    // ---------- helpers ----------

    // لو طلبين بنفس الرقم القومي وصلوا في نفس اللحظة، الفحص العادي بيعدّي الاتنين
    // والـ Unique Index في الداتابيز هو اللي بيرفض التاني، فنحوّل الخطأ لـ 409
    private async Task SaveStudentAsync()
    {
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (
            ex.InnerException?.Message.Contains("IX_Students_NationalId") == true)
        {
            throw new ConflictException("National ID already exists");
        }
    }
    private async Task EnsureAcademicYearExistsAsync(int academicYearId)
    {
        var exists = await _db.AcademicYears.AnyAsync(y => y.Id == academicYearId);
        if (!exists) throw new BadRequestException("Academic year does not exist");
    }

    private async Task EnsureNationalIdUniqueAsync(string nationalId, int? excludeStudentId)
    {
        var exists = await _db.Students
            .AnyAsync(s => s.NationalId == nationalId && s.Id != excludeStudentId);

        if (exists) throw new ConflictException("National ID already exists");
    }

    private static StudentDto ToDto(Student s)
    {
        string? grade = null;
        if (s.Grades.Count > 0)
        {
            var total = s.Grades.Sum(g => g.Term1 + g.Term2);
            grade = GradeCalculator.GetGrade(total, s.Grades.Count * GradeCalculator.MaxSubjectTotal);
        }

        return new StudentDto
        {
            Id = s.Id,
            Name = s.Name,
            NationalId = s.NationalId,
            AcademicYearId = s.AcademicYearId,
            AcademicYear = s.AcademicYear.Name,
            Grade = grade
        };
    }
}