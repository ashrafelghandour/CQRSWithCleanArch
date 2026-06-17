using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Common;
using Domin.Entites;
using MediatR;

namespace Application.Todos.Queries
{
    public sealed record GetTodoQuery(Guid Id) : IRequest<Todo>;
    public sealed class GetTodoQueryHandler(IAppDbContext context) : IRequestHandler<GetTodoQuery, Todo>
    {
        public async Task<Todo> Handle(GetTodoQuery request, CancellationToken cancellationToken)
        {
            return await context.Todos.FindAsync([request.Id] , cancellationToken);
        }
    }
        
}
