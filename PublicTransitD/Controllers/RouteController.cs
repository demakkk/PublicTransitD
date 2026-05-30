using Microsoft.AspNetCore.Mvc;

namespace PublicTransitD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RouteController : ControllerBase
{
    private static readonly List<string> Routes =
        new() { "Маршрут 5", "Маршрут 12", "Маршрут 23" };

    [HttpGet]
    public IActionResult GetAll() => Ok(Routes);

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (id < 0 || id >= Routes.Count)
            return NotFound();
        return Ok(Routes[id]);
    }
}