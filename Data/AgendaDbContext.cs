using Microsoft.EntityFrameworkCore;
using AgendaApi.Models;

namespace AgendaApi.Data
{
    public class AgendaDbContext : DbContext
    {
        public AgendaDbContext(DbContextOptions<AgendaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contato> Contatos { get; set; } = null!;
    }
}
