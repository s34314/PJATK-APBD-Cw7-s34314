using ComputerApi.DTOs;

namespace ComputerApi.Services;

public interface IPCService
{
    Task<IEnumerable<PCListDto>> GetAllAsync();
    Task<PCDetailDto?> GetByIdWithComponentsAsync(int id);
    Task<PCListDto> CreateAsync(PCRequestDto dto);
    Task<PCListDto?> UpdateAsync(int id, PCRequestDto dto);
    Task<bool> DeleteAsync(int id);
}
