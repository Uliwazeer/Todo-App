using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private static List<TodoItem> items = new();

        [HttpGet]
        public IActionResult GetAll() => Ok(items);

        [HttpPost]
        public IActionResult Add(TodoItem item)
        {
            item.Id = items.Count + 1;
            items.Add(item);
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            items.Remove(item);
            return NoContent();
        }
    }
}
