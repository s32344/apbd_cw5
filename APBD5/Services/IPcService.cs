using APBD5.DTOs;

namespace APBD5.Services;

public interface IPcService
{
    Task<IEnumerable<PcDto>> GetAllPcsAsync();
    Task<PcWithComponentsDto?> GetPcWithComponentsAsync(int pcId);
    Task<PcDto> CreatePcAsync(PcRequestDto dto);
    Task<bool> UpdatePcAsync(int id, PcRequestDto dto);
    Task<bool> DeletePcAsync(int id);
}