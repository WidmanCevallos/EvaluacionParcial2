using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data
{
    public class ServerDbContext : DbContext
    {
        public ServerDbContext(DbContextOptions<ServerDbContext> options) : base(options)
        {
        }
        public DbSet<backend.Models.Asignacion> Asignacion { get; set; }
        public DbSet<backend.Models.Cuidador> Cuidador { get; set; }
        public DbSet<backend.Models.Nino> Nino { get; set; }
    }
}
