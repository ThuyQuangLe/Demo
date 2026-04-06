using System.ComponentModel.DataAnnotations;

namespace DuAnTest.Domain.Entities;

public class Holiday
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString(); 

    public string HolidayName { get; set; }
    
    public DateTime Date { get; set; }
    
    public bool IsPaid { get; set; }
}