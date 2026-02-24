using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Bussines.Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   public class CurrencyController : ControllerBase
{
    private readonly TcmbService _service;

    public CurrencyController(TcmbService service)
    {
        _service = service;
    }

    // Bugünün kurunu manuel çek
    [HttpPost("fetch-today")]
    public async Task<IActionResult> FetchToday()
    {
        await _service.SaveUsdRateAsync(DateTime.Today);
        return Ok("Bugünün USD kuru kaydedildi.");
    }

    // İstenilen tarihin kurunu çek
    [HttpPost("fetch-by-date")]
    public async Task<IActionResult> FetchByDate(DateTime date)
    {
        await _service.SaveUsdRateAsync(date);
        return Ok($"{date:dd.MM.yyyy} USD kuru kaydedildi.");
    }
    
}

}
