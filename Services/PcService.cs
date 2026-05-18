using Microsoft.EntityFrameworkCore;
using tutorial7_computer_api.Data;
using tutorial7_computer_api.DTOs;
using tutorial7_computer_api.Models;

namespace tutorial7_computer_api.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PcResponseDto>> GetAllAsync()
    {
        return await _context.PCs
            .Select(pc => new PcResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<List<PcComponentResponseDto>?> GetComponentsAsync(int id)
    {
        bool pcExists = await _context.PCs.AnyAsync(pc => pc.Id == id);

        if (!pcExists)
        {
            return null;
        }

        return await _context.PCComponents
            .Where(pc => pc.PCId == id)
            .Select(pc => new PcComponentResponseDto
            {
                Code = pc.Component.Code,
                Name = pc.Component.Name,
                Description = pc.Component.Description,
                Amount = pc.Amount,
                ComponentType = pc.Component.ComponentType.Name,
                Manufacturer = pc.Component.ComponentManufacturer.FullName
            })
            .ToListAsync();
    }

    public async Task<PcResponseDto> CreateAsync(PcRequestDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return ToDto(pc);
    }

    public async Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto dto)
    {
        var pc = await _context.PCs.FindAsync(id);

        if (pc == null)
        {
            return null;
        }

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();

        return ToDto(pc);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);

        if (pc == null)
        {
            return false;
        }

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();

        return true;
    }

    private static PcResponseDto ToDto(PC pc)
    {
        return new PcResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }
}