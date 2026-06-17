
using Application.Common;
using Domin.Entites;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Todos.Queries
{
    public sealed record GetTodosQuery : IRequest<List<Todo>>;
    
    public sealed class GetTodosQueryHandler(IAppDbContext context) : IRequestHandler<GetTodosQuery, List<Todo>>
    {
        public async Task<List<Todo>> Handle(GetTodosQuery request, CancellationToken cancellationToken)
        {
            return await context.Todos.ToListAsync(cancellationToken);
        }
    }
    
}