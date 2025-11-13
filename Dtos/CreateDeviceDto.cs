namespace Domotic_Server.Dtos;

public record CreateDeviceDto(
    int PieceId,
    string Name,
    string Description
);