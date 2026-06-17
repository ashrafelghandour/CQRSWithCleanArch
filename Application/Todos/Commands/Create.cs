using Application.Common;
using Domin.Entites;
using FluentValidation;
using MediatR;
using Microsoft.IdentityModel.Tokens;

namespace Application.Todos.Commands
{
    public sealed record CreateTodoCommand(string Title, bool isCompleted) : IRequest<Guid>;
    
    public class CreateTodoCommandValidator  : AbstractValidator<CreateTodoCommand>
    {
        public CreateTodoCommandValidator()
        {
            RuleFor( x =>
             x.Title 
            ).NotEmpty().WithMessage("Title is required")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters");
        }
    }

 public sealed class CreateTodoCommandHandler(IAppDbContext appDbContext) : IRequestHandler<CreateTodoCommand, Guid>
 {
  public Task<Guid> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
        {
            var todo = new Todo
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
            };

            appDbContext.Todos.Add(todo);
            appDbContext.SaveChangesAsync(cancellationToken);
            return Task.FromResult(todo.Id);    
        }
 }
}
