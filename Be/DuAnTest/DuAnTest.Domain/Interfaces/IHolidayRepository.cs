using DuAnTest.Domain.Entities;

namespace DuAnTest.Domain.Interfaces;

public interface IHolidayRepository
{
    Task<IEnumerable<Holiday>> GetAllAsync();
    // Đổi int thành string ở đây
    Task<Holiday?> GetByIdAsync(string id); 
    Task AddAsync(Holiday holiday);
    Task UpdateAsync(Holiday holiday);
    // Đổi int thành string nếu hàm Delete nhận id, hoặc để nhận Holiday entity
    Task DeleteAsync(Holiday holiday);
}