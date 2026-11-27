// ILookupService.cs
using GradingSystem.BLL.Dtos;

namespace GradingSystem.BLL.Interfaces;

public interface ILookupService
{
    Task<List<LookupDto>> GetAcademicYearsAsync();
    Task<List<LookupDto>> GetSubjectsAsync();
}