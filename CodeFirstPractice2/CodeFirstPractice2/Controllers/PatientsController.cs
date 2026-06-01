using CodeFirstPractice2.Exceptions;
using CodeFirstPractice2.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstPractice2.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController(IDbService dbService) : ControllerBase
{
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        try
        {
            await dbService.DeletePatient(id);
            return NoContent();
        }
        catch (PatientNotFoundException)
        {
            return NotFound();
        }
        catch (AppointmentCollisionException)
        {
            return Conflict();
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }
}