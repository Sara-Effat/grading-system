// IStudentService.cs
using GradingSystem.BLL.Dtos;

namespace GradingSystem.BLL.Interfaces;

public interface IStudentService
{
    Task<List<StudentDto>> GetAllAsync(string? search);
    Task<StudentDto> GetByIdAsync(int id);
    Task<StudentDto> CreateAsync(SaveStudentDto dto);
    Task<StudentDto> UpdateAsync(int id, SaveStudentDto dto);
    Task DeleteAsync(int id);
    Task<StudentGradesDto> GetGradesAsync(int id);
}