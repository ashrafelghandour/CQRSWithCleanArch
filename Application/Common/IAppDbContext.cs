
using Domin.Entites;
using Microsoft.EntityFrameworkCore;

namespace Application.Common
{
    public interface IAppDbContext
    {
            DbSet<Todo> Todos { get; set; }
          Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}