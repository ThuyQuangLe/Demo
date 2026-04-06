using DuAnTest.Application.DTOs;
using DuAnTest.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DuAnTest.Api_.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HolidaysController : ControllerBase
{
    private readonly IHolidayService _holidayService;

    public HolidaysController(IHolidayService holidayService)
    {
        _holidayService = holidayService;
    }

    // GET: api/Holidays
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _holidayService.GetAllHolidaysAsync();
        return Ok(result);
    }

    // POST: api/Holidays/create    
    [HttpPost("create")] // Thêm "create" vào đây
    public async Task<IActionResult> Create(HolidayDto dto)
    {
        await _holidayService.CreateHolidayAsync(dto);
        return Ok(new { message = "Thêm ngày lễ thành công!" });
    }

    // PUT: api/Holidays/update/{id}
    [HttpPut("update/{id}")] // Thêm "update/" trước {id}
    public async Task<IActionResult> Update(string id, HolidayDto dto)
    {
        var existing = await _holidayService.GetHolidayByIdAsync(id);
        if (existing == null) return NotFound(new { message = "Không tìm thấy ngày lễ!" });

        await _holidayService.UpdateHolidayAsync(id, dto);
        return Ok(new { message = "Cập nhật thành công!" });
    }

    // DELETE: api/Holidays/delete/{id}
    [HttpDelete("delete/{id}")] // Thêm "delete/" trước {id}
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _holidayService.GetHolidayByIdAsync(id);
        if (existing == null) return NotFound(new { message = "Không tìm thấy ngày lễ!" });

        await _holidayService.DeleteHolidayAsync(id);
        return Ok(new { message = "Xóa thành công!" });
    }
    [HttpGet("export-excel")]
    public async Task<IActionResult> ExportExcel()
    {
        // Gọi hàm từ Service bạn vừa viết
        var fileBytes = await _holidayService.ExportHolidaysToExcelAsync();
    
        var fileName = $"Danh_Sach_Ngay_Le_{DateTime.Now:yyyyMMddHHmm}.xlsx";
    
        // Trả về file định dạng Excel chuẩn
        return File(
            fileBytes, 
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
            fileName
        );
    }
}