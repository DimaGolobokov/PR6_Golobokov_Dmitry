using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("Todo")]
public class TaskController : ControllerBase
{
    private readonly TaskRepository _repo;

    public TaskController(TaskRepository repo) => _repo = repo;

    [HttpGet]
    public IEnumerable<Services.Task> GetList() => _repo.Tasks;

    [HttpGet("{id}")]
    public Services.Task? FindTask(int id) => _repo.GetById(id);

    [HttpPost("add")]
    public Services.Task Create([FromQuery] string text, [FromQuery] string status)
    {
        _repo.Insert(text, status);
        return _repo.Tasks[^1];
    }

    [HttpPut("update/{id}")]
    public Services.Task? Update(int id, [FromQuery] string status)
    {
        _repo.ModifyStatus(id, status);
        return _repo.GetById(id);
    }

    [HttpDelete("delete/{id}")]
    public bool Remove(int id) => _repo.Remove(id);
}
