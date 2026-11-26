using Microsoft.AspNetCore.Mvc;

namespace EmployeeLearningApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{

    [HttpPost]
    public IActionResult Create()
    {
        return StatusCode(201, "Employee created");
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok("Here are your employees!");
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        return Ok($"Employee {id}");
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id)
    {
        return Ok($"Updating employee {id}");
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return Ok($"Deleting employee {id}");
    }
}