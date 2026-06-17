using Application.Todos.Commands;
using Application.Todos.Queries;
using Domin.Entites;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class TodoController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return  Ok(await mediator.Send(new GetTodosQuery()));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var todo  = await mediator.Send(new GetTodoQuery(id));
            if(todo is null)   
                 return NotFound();

            return Ok(todo);    

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Todo todo)
        {
            var result = await mediator.Send(new UpdateCommand(id, todo.Title, todo.IsCompleted));
            if (!result)
             return NotFound();
             
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> AddTodo([FromBody] Todo todo)
        {
            var id = await mediator.Send(new CreateTodoCommand(todo.Title, todo.IsCompleted));
           
            return CreatedAtAction(nameof(Get), new { id }, null);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await mediator.Send(new DeleteCommand(id));
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}