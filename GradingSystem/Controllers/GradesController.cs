using GradingSystem.BLL.Dtos;
using GradingSystem.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GradingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    private readonly IGradeService _service;

    public GradesController(IGradeService service) => _service = service;

    // GET api/grades/subject/1
    [HttpGet("subject/{subjectId:int}")]
    public async Task<ActionResult<GradingPageDto>> GetBySubject(int subjectId)
        => Ok(await _service.GetBySubjectAsync(subjectId));

    // PUT api/grades  (إضافة أو تعديل درجة طالب في مادة)
    [HttpPut]
    public async Task<ActionResult<GradingRowDto>> Save(SaveGradeDto dto)
        => Ok(await _service.SaveAsync(dto));
}