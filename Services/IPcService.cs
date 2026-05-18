using tutorial7_computer_api.DTOs;

namespace tutorial7_computer_api.Services;

public interface IPcService
{
    Task<List<PcResponseDto>> GetAllAsync();
    Task<List<PcComponentResponseDto>?> GetComponentsAsync(int id);
    Task<PcResponseDto> CreateAsync(PcRequestDto dto);
    Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto dto);
    Task<bool> DeleteAsync(int id);
}