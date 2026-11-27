// IGradeService.cs
using GradingSystem.BLL.Dtos;

namespace GradingSystem.BLL.Interfaces;

public interface IGradeService
{
    Task<GradingPageDto> GetBySubjectAsync(int subjectId);
    Task<GradingRowDto> SaveAsync(SaveGradeDto dto);
}