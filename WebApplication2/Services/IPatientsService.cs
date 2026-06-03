using WebApplication2.DTOs;

namespace WebApplication2.Services;

public interface IPatientsService {
     Task<ICollection<PatientResponse>> GetAllAsync(string? search, CancellationToken cancellation);
     Task AddBedAssignmentAsync(string pesel, BedAssignmentsRequest request, CancellationToken cancellation);
}