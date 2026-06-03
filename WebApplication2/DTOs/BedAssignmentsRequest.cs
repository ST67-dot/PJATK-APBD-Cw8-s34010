using System.ComponentModel.DataAnnotations;

namespace WebApplication2.DTOs;

public record BedAssignmentsRequest(
    [Required] DateTime From,
    DateTime? To,
    [Required, MaxLength(300)] string BedType,
    [Required,MaxLength(300)] string Ward
    );