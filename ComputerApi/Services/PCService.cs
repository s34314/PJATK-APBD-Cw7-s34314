using ComputerApi.DTOs;
using ComputerApi.Models;
using ComputerApi.Repositories;

namespace ComputerApi.Services;

public class PCService : IPCService
{
    private readonly IPCRepository _repository;

    public PCService(IPCRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PCListDto>> GetAllAsync()
    {
        var pcs = await _repository.GetAllAsync();
        return pcs.Select(MapToListDto);
    }

    public async Task<PCDetailDto?> GetByIdWithComponentsAsync(int id)
    {
        var pc = await _repository.GetByIdWithComponentsAsync(id);
        if (pc is null) return null;

        return new PCDetailDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponents.Select(pcc => new PCComponentDto
            {
                Amount = pcc.Amount,
                Component = new ComponentDto
                {
                    Code = pcc.Component.Code,
                    Name = pcc.Component.Name,
                    Description = pcc.Component.Description,
                    Manufacturer = new ManufacturerDto
                    {
                        Id = pcc.Component.Manufacturer.Id,
                        Abbreviation = pcc.Component.Manufacturer.Abbreviation,
                        FullName = pcc.Component.Manufacturer.FullName,
                        FoundationDate = pcc.Component.Manufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto
                    {
                        Id = pcc.Component.Type.Id,
                        Abbreviation = pcc.Component.Type.Abbreviation,
                        Name = pcc.Component.Type.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PCListDto> CreateAsync(PCRequestDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        var created = await _repository.AddAsync(pc);
        return MapToListDto(created);
    }

    public async Task<PCListDto?> UpdateAsync(int id, PCRequestDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        var updated = await _repository.UpdateAsync(id, pc);
        if (updated is null) return null;

        return MapToListDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static PCListDto MapToListDto(PC pc) => new()
    {
        Id = pc.Id,
        Name = pc.Name,
        Weight = pc.Weight,
        Warranty = pc.Warranty,
        CreatedAt = pc.CreatedAt,
        Stock = pc.Stock
    };
}
