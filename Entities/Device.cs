using Domotic_Server.Dtos;

namespace Domotic_Server.Entities;

public class Device {
    int Id;
    int pieceId;
    string name;
    string? description;
    
    public Device(int id, int pieceId, string name, string? description) {
        this.pieceId = pieceId;
        this.name = name;
        this.description = description;
    }

    public Device(int id, CreateDeviceDto createDeviceDto)
    {
        Id = id;
        pieceId = createDeviceDto.PieceId;
        name = createDeviceDto.Name;
        description = createDeviceDto.Description;
    }
}