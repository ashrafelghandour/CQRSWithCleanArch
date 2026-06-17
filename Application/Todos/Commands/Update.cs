using System.Data;
using Application.Common;
using FluentValidation;
using MediatR;

namespace Application.Todos.Commands
{
    public sealed record UpdateCommand(Guid Id, string Title, bool IsCompleted) : IRequest<bool>;
    
    public class UpdateCommandValidator : AbstractValidator<UpdateCommand>
    {
        UpdateCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty()
            .WithMessage("Title is required");
            RuleFor(x => x.Id).NotEmpty()
            .WithMessage("Id is required");
            

        }
    }

 public sealed class UpdateCommandHandler(IAppDbContext context) : IRequestHandler<UpdateCommand, bool>
 {
  public Task<bool> Handle(UpdateCommand request, CancellationToken cancellationToken)
        {
            var todo = context.Todos.Find(request.Id);
            if(todo is null)
            return Task.FromResult(false);

            todo.Title = request.Title;
            todo.IsCompleted = request.IsCompleted;
            context.SaveChangesAsync(cancellationToken);
            return Task.FromResult(true);
           
        }
      }
 }