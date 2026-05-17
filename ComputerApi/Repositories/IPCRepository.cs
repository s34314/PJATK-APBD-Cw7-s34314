using ComputerApi.Models;

namespace ComputerApi.Repositories;

public interface IPCRepository
{
    Task<IEnumerable<PC>> GetAllAsync();
    Task<PC?> GetByIdWithComponentsAsync(int id);
    Task<PC> AddAsync(PC pc);
    Task<PC?> UpdateAsync(int id, PC pc);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
