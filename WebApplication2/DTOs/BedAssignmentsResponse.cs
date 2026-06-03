namespace WebApplication2.DTOs;

public record BedAssignmentsResponse(
    int Id,
    DateTime From,
    DateTime? To,
    BedResponse Bed
    );