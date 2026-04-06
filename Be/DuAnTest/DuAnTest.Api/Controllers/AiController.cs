using System.Text;
using DuAnTest.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Net.Http;

namespace DuAnTest.Api_.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AiController : ControllerBase
{
    private readonly AppDbContext _context;
    // API Key của bạn: AIzaSyD3j6NeQqYSS1YUhy5-xZMzFRNpLyF8xJc
    private readonly string _apiKey = "AIzaSyD3j6NeQqYSS1YUhy5-xZMzFRNpLyF8xJc"; 
    private readonly HttpClient _httpClient;

    public AiController(AppDbContext context, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClient = httpClientFactory.CreateClient();
    }

    [HttpPost("chat")]
    public async Task<IActionResult> ChatWithHolidays([FromBody] string userQuestion)
    {
        try 
        {
            // 1. Lấy dữ liệu từ DB
            var holidays = await _context.Holidays.ToListAsync();
            var holidayData = string.Join("\n", holidays.Select(h => 
                $"- {h.HolidayName}: Ngày {h.Date:dd/MM/yyyy}, {(h.IsPaid ? "Có lương" : "Không lương")}"));

            // 2. Prompt
            var fullPrompt = $@"Bạn là trợ lý nhân sự. Danh sách ngày lễ: {holidayData}. 
                               Dựa vào đó trả lời câu hỏi: '{userQuestion}'. Trả lời ngắn gọn bằng tiếng Việt.";

            // 3. Body (Cấu hình an toàn cho mọi Model)
            var requestBody = new {
                contents = new[] {
                    new { parts = new[] { new { text = fullPrompt } } }
                }
            };

            // 4. URL DÙNG GEMINI-PRO (Model này cực kỳ ổn định, tránh lỗi 404)
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            // 5. Gọi API
            var response = await _httpClient.PostAsync(url, content);
            var jsonString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new { message = "Lỗi từ Google AI", detail = jsonString });
            }

            // 6. Bóc tách kết quả
            dynamic data = JsonConvert.DeserializeObject(jsonString);
            string aiResponse = data.candidates[0].content.parts[0].text;

            return Ok(new { answer = aiResponse });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}