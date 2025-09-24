using Microsoft.AspNetCore.Mvc;
using TodoNet.Services;
using TodoNet.Models.DTOs;
using TodoNet.Models;

namespace TodoNet.Controllers;

[ApiController]
[Route("/items/")]
public class TodoItemsController : ControllerBase
{
    private readonly ITodoItemsService _service;

    public TodoItemsController(ITodoItemsService Service)
    {
        _service = Service;
    }

    [HttpGet]
    public async Task<IActionResult> All()
    {
        return Ok(await _service.GetAll());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        TodoItem? item = await _service.GetById(id);
        if (item == null)
            return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] TodoItemDTO itemDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        TodoItem item = new TodoItem(itemDto.Name, itemDto.IsCompleted);

        if (await _service.Save(item))
        {
            itemDto.Id = item.Id;
            itemDto.CreatedAt = item.CreatedAt;
            return CreatedAtAction(nameof(Get), new { id = itemDto.Id }, itemDto);
        }
        return BadRequest("A TodoItem should has name and isCompleted fields");
    }

    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        TodoItem? item = await _service.GetById(id);
        if (item == null)
            return NotFound();
        
        if (await _service.MarkAsCompleted(id))
            return Ok();
        return BadRequest();
    }

    [HttpPatch("{id:int}/uncomplete")]
    public async Task<IActionResult> Uncomplete(int id)
    {
        TodoItem? item = await _service.GetById(id);
        if (item == null)
            return NotFound();
        
        if (await _service.MarkAsUncompleted(id))
            return Ok();
        return BadRequest();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _service.RemoveById(id))
            return NoContent();
        return NotFound();
    }
}