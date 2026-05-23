using Microsoft.EntityFrameworkCore;
using APBD5.Context;
using APBD5.DTOs;
using APBD5.Entities;

namespace APBD5.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context) { _context = context; }

    public async Task<IEnumerable<PcDto>> GetAllPcsAsync()
    {
        return await _context.Pcs.Select(p => new PcDto
        {
            Id = p.Id, Name = p.Name, Weight = p.Weight, Warranty = p.Warranty, CreatedAt = p.CreatedAt, Stock = p.Stock
        }).ToListAsync();
    }

    public async Task<PcWithComponentsDto?> GetPcWithComponentsAsync(int pcId)
    {
        var pc = await _context.Pcs
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Manufacturer)
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Type)
            .FirstOrDefaultAsync(p => p.Id == pcId);

        if (pc == null) return null;

        return new PcWithComponentsDto
        {
            Id = pc.Id, Name = pc.Name, Weight = pc.Weight, Warranty = pc.Warranty, CreatedAt = pc.CreatedAt, Stock = pc.Stock,
            Components = pc.PcComponents.Select(c => new PcComponentItemDto
            {
                Amount = c.Amount,
                Component = new ComponentDetailDto
                {
                    Code = c.Component.Code,
                    Name = c.Component.Name,
                    Description = c.Component.Description,
                    Manufacturer = new ManufacturerDto { Id = c.Component.Manufacturer.Id, Abbreviation = c.Component.Manufacturer.Abbreviation, FullName = c.Component.Manufacturer.FullName, FoundationDate = c.Component.Manufacturer.FoundationDate },
                    Type = new TypeDto { Id = c.Component.Type.Id, Abbreviation = c.Component.Type.Abbreviation, Name = c.Component.Type.Name }
                }
            }).ToList()
        };
    }

    public async Task<PcDto> CreatePcAsync(PcRequestDto dto)
    {
        var newPc = new Pc { Name = dto.Name, Weight = dto.Weight, Warranty = dto.Warranty, CreatedAt = dto.CreatedAt, Stock = dto.Stock };
        _context.Pcs.Add(newPc);
        await _context.SaveChangesAsync();
        return new PcDto { Id = newPc.Id, Name = newPc.Name, Weight = newPc.Weight, Warranty = newPc.Warranty, CreatedAt = newPc.CreatedAt, Stock = newPc.Stock };
    }

    public async Task<bool> UpdatePcAsync(int id, PcRequestDto dto)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(p => p.Id == id);
        if (pc == null) return false;

        pc.Name = dto.Name; pc.Weight = dto.Weight; pc.Warranty = dto.Warranty; pc.CreatedAt = dto.CreatedAt; pc.Stock = dto.Stock;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePcAsync(int id)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(p => p.Id == id);
        if (pc == null) return false;

        _context.Pcs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}