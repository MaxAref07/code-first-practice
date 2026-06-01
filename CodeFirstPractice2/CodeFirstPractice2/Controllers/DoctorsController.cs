using CodeFirstPractice2.DTOs;
using CodeFirstPractice2.Models;
using CodeFirstPractice2.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstPractice2.Controllers;

[Route("api/doctors")]
[ApiController]
public class DoctorsController(IDbService dbService) : ControllerBase
{
    [HttpGet("{doctorId}")]
    public async Task<ActionResult<DoctorDto>> GetDoctor(int doctorId)
    {
        try
        {
            var doctor = await dbService.GetDoctor(doctorId);
            return doctor;
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}