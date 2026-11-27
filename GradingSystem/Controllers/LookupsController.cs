using GradingSystem.BLL.Dtos;
using GradingSystem.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GradingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LookupsController : ControllerBase
{
    private readonly ILookupService _service;

    public LookupsController(ILookupService service) => _service = service;

    [HttpGet("academic-years")]
    public async Task<ActionResult<List<LookupDto>>> GetAcademicYears()
        => Ok(await _service.GetAcademicYearsAsync());

    [HttpGet("subjects")]
    public async Task<ActionResult<List<LookupDto>>> GetSubjects()
        => Ok(await _service.GetSubjectsAsync());
}