namespace DuAnTest.Application.DTOs;

public class HolidayDto
{
    public string? Id { get; set; } // Thêm dòng này để chứa GUID từ Entity
    public string HolidayName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool IsPaid { get; set; }
}