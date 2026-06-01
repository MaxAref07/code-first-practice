using CodeFirstPractice2.DTOs;
using CodeFirstPractice2.Exceptions;
using CodeFirstPractice2.Models;
using CodeFirstPractice2.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstPractice2.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController(IDbService dbService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto createAppointmentDto)
    {
        try
        {
            await dbService.CreateAppointment(createAppointmentDto);
            return Ok();
        }
        catch (PatientNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (DoctorNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidDateException ex)
        {
            return Conflict(ex.Message);
        }
        catch (AppointmentCollisionException ex)
        {
            return Conflict(ex.Message);
        }
        catch (Exception e)
        {
            return BadRequest(e);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAppointment(int id, [FromBody] UpdateAppointmentDto updateAppointmentDto)
    {
        try
        {
            await dbService.UpdateAppointment(id, updateAppointmentDto);
            return NoContent();
        }
        catch (AppointmentNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidDateException)
        {
            return BadRequest();
        }
        catch (AppointmentCollisionException)
        {
            return Conflict();
        }
        catch (Exception e)
        {
            return BadRequest(e);
        }
    }
}