namespace WebApplication2.DTOs;

public record PatientResponse(
    string Pesel,
    string FirstName,
    string LastName,
    int Age,
    string Sex,
    List<AdmissionResponse> Admissions,
    List<BedAssignmentsResponse> BedAssignments
    );