using kolokwium.Exceptions;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.DTOs;
using WebApplication2.Services;

namespace WebApplication2.Controllers;


[ApiController]
[Route("api/patients")]
public class PatientController(IPatientsService service): ControllerBase {
    [HttpGet]
    public Task<ICollection<PatientResponse>> GetAll([FromQuery] string?  search, CancellationToken cancellationToken) =>
          service.GetAllAsync(search, cancellationToken);

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed([FromRoute] string pesel, [FromBody] BedAssignmentsRequest request,
        CancellationToken cancellation) {
        try {
            await service.AddBedAssignmentAsync(pesel, request, cancellation);
            return Created();
        }
        catch (NotFoundException e) {
            return NotFound(e.Message);
        }
        catch (ConflictException e) {
            return Conflict(e.Message);
        }
    }
    
}