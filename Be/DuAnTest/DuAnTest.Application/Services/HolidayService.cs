using DuAnTest.Application.DTOs;
using DuAnTest.Domain.Entities;
using DuAnTest.Domain.Interfaces;
using ClosedXML.Excel; // 1. Thêm cái này
using System.IO;       // 2. Thêm cái này

namespace DuAnTest.Application.Services;

public class HolidayService : IHolidayService
{
    private readonly IHolidayRepository _holidayRepository;

    public HolidayService(IHolidayRepository holidayRepository)
    {
        _holidayRepository = holidayRepository;
    }

    public async Task<IEnumerable<HolidayDto>> GetAllHolidaysAsync()
    {
        var holidays = await _holidayRepository.GetAllAsync();
        return holidays.Select(h => new HolidayDto
        {
            Id = h.Id, // Bây giờ h.Id là string, DTO.Id cũng là string => Hết lỗi
            HolidayName = h.HolidayName,
            Date = h.Date,
            IsPaid = h.IsPaid
        });
    }
    public async Task<byte[]> ExportHolidaysToExcelAsync()
    {
        var holidays = await _holidayRepository.GetAllAsync();

        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Danh Sách Ngày Lễ");

            // Đặt tiêu đề cho các cột (Dòng 1)
            worksheet.Cell(1, 1).Value = "Tên Ngày Lễ";
            worksheet.Cell(1, 2).Value = "Ngày";
            worksheet.Cell(1, 3).Value = "Nghỉ Có Lương";

            // Định dạng tiêu đề (In đậm, màu nền)
            var header = worksheet.Row(1);
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.BabyBlue;

            // Đổ dữ liệu từ danh sách vào Excel (Bắt đầu từ dòng 2)
            int row = 2;
            foreach (var item in holidays)
            {
                worksheet.Cell(row, 1).Value = item.HolidayName;
                worksheet.Cell(row, 2).Value = item.Date.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 3).Value = item.IsPaid ? "Có" : "Không";
                row++;
            }

            // Tự động căn chỉnh độ rộng cột
            worksheet.Columns().AdjustToContents();

            // Xuất ra mảng byte để gửi về Client
            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
        }
    }

    // Đổi 'int id' thành 'string id'
    public async Task<HolidayDto?> GetHolidayByIdAsync(string id) 
    {
        var h = await _holidayRepository.GetByIdAsync(id);
        if (h == null) return null;

        return new HolidayDto
        {
            Id = h.Id,
            HolidayName = h.HolidayName,
            Date = h.Date,
            IsPaid = h.IsPaid
        };
    }

    public async Task CreateHolidayAsync(HolidayDto holidayDto)
    {
        var holiday = new Holiday()
        {
            // Id sẽ tự sinh Guid trong Entity, không cần gán ở đây
            HolidayName = holidayDto.HolidayName,
            Date = holidayDto.Date,
            IsPaid = holidayDto.IsPaid
        };
        await _holidayRepository.AddAsync(holiday);
    }

    // Đổi 'int id' thành 'string id'
    public async Task UpdateHolidayAsync(string id, HolidayDto holidayDto)
    {
        var existingHoliday = await _holidayRepository.GetByIdAsync(id);
        if (existingHoliday != null)
        {
            existingHoliday.HolidayName = holidayDto.HolidayName;
            existingHoliday.Date = holidayDto.Date;
            existingHoliday.IsPaid = holidayDto.IsPaid;

            await _holidayRepository.UpdateAsync(existingHoliday);
        }
    }

    // Đổi 'int id' thành 'string id'
    public async Task DeleteHolidayAsync(string id)
    {
        var holiday = await _holidayRepository.GetByIdAsync(id);
        if (holiday != null)
        {
            await _holidayRepository.DeleteAsync(holiday); 
        }
    }
}