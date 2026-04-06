using DuAnTest.Application.DTOs;

namespace DuAnTest.Application.Services;

public interface IHolidayService
{
    Task<IEnumerable<HolidayDto>> GetAllHolidaysAsync();
    // Đổi TẤT CẢ int thành string
    Task<HolidayDto?> GetHolidayByIdAsync(string id); 
    Task CreateHolidayAsync(HolidayDto holidayDto);
    Task UpdateHolidayAsync(string id, HolidayDto holidayDto);
    Task DeleteHolidayAsync(string id);
    // PHẢI CÓ DÒNG NÀY
    Task<byte[]> ExportHolidaysToExcelAsync();
}