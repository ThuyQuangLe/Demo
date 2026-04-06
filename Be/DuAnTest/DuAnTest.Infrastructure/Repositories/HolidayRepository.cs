using DuAnTest.Domain.Entities;
using DuAnTest.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuAnTest.Infrastructure.Repositories;

public class HolidayRepository : IHolidayRepository
{
    private readonly AppDbContext _context;

    public HolidayRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Holiday>> GetAllAsync()
    {
        return await _context.Holidays.ToListAsync();
    }

    // 1. Sửa 'int id' thành 'string id'
    public async Task<Holiday?> GetByIdAsync(string id)
    {
        return await _context.Holidays.FindAsync(id);
    }

    public async Task AddAsync(Holiday holiday)
    {
        await _context.Holidays.AddAsync(holiday);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Holiday holiday)
    {
        _context.Holidays.Update(holiday);
        await _context.SaveChangesAsync();
    }

    // 2. Sửa hàm Xóa để nhận đối tượng Holiday (Khuyên dùng) 
    // Hoặc sửa thành string id nếu bạn muốn xóa theo ID
    public async Task DeleteAsync(Holiday holiday)
    {
        _context.Holidays.Remove(holiday);
        await _context.SaveChangesAsync();
    }
}