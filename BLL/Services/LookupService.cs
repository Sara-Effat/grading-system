using GradingSystem.BLL.Dtos;
using GradingSystem.BLL.Interfaces;
using GradingSystem.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace GradingSystem.BLL.Services;

public class LookupService : ILookupService
{
    private readonly AppDbContext _db;

    public LookupService(AppDbContext db) => _db = db;

    public Task<List<LookupDto>> GetAcademicYearsAsync() =>
        _db.AcademicYears.AsNoTracking()
            .OrderBy(y => y.Id)
            .Select(y => new LookupDto { Id = y.Id, Name = y.Name })
            .ToListAsync();

    public Task<List<LookupDto>> GetSubjectsAsync() =>
        _db.Subjects.AsNoTracking()
            .OrderBy(s => s.Id)
            .Select(s => new LookupDto { Id = s.Id, Name = s.Name })
            .ToListAsync();
}