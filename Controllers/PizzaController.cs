
using Microsoft.AspNetCore.Mvc;
using my1_microsoft.Models;
using my1_microsoft.Services;

namespace my1_microsoft.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PizzaController : ControllerBase
{
    public PizzaController()
    {
    }
    [HttpGet]
    public ActionResult<List<Pizzaa>> GetAll() => PizzaServices.GetAll();
    [HttpGet("{id}")]
    public ActionResult<Pizzaa> GetById(int id)
    {
        var pizzaa = PizzaServices.GetById(id);
        if (pizzaa is null)
            return NotFound();
        return pizzaa;
    }
    [HttpPost]
    public IActionResult Create(Pizzaa pizzaa)    {
        PizzaServices.Add(pizzaa);
        return CreatedAtAction(nameof(GetById), new { id = pizzaa.Id }, pizzaa);
    }
    [HttpPut("{id}")]
    public IActionResult Update(int id, Pizzaa pizzaa)
    {
        if (id != pizzaa.Id)
            return BadRequest();
        var existingPizzaa = PizzaServices.GetById(id);
        if (existingPizzaa is null)
            return NotFound();
        PizzaServices.Update(pizzaa);
        return NoContent();
    }
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var pizzaa = PizzaServices.GetById(id);
        if (pizzaa is null)
            return NotFound();
        PizzaServices.Delete(id);
        return NoContent();
    }
}