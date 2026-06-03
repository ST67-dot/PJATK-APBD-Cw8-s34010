namespace WebApplication2.DTOs;

public record BedResponse(
    int Id,
    BedTypeResponse BedType,
    RoomResponse Room);