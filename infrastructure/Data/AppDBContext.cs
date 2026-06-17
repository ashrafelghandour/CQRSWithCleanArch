
using Application.Common;
using Domin.Entites;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Data
{
    public class AppDBContext(DbContextOptions<AppDBContext> options) : DbContext(options), IAppDbContext
    {
        public DbSet<Todo> Todos { get; set; }
    }
}