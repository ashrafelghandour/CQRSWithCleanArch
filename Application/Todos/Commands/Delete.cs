using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Common;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Todos.Commands
{
    public sealed record DeleteCommand(Guid Id) : IRequest<bool>;
   public class DeleteCommandValidator : AbstractValidator<DeleteCommand>
    {
        public DeleteCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required");
        }
    }
    public sealed class DeleteCommandHandler(IAppDbContext context) : IRequestHandler<DeleteCommand, bool>
    {
        public async Task<bool> Handle(DeleteCommand request, CancellationToken cancellationToken)
        {
            var todo = await context.Todos.SingleOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (todo == null)
            {
                return false;
            }

            context.Todos.Remove(todo);
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
  
    }
}