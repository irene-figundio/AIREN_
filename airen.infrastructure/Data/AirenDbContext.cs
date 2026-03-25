using Microsoft.EntityFrameworkCore;
using airen.core.Models;

namespace airen.infrastructure.Data
{
    public class AirenDbContext : DbContext
    {
        public AirenDbContext(DbContextOptions<AirenDbContext> options) : base(options)
        {
        }

        public DbSet<Character> Characters { get; set; }
        public DbSet<Story_state> Story_States { get; set; }
        public DbSet<Post_history> Post_Histories { get; set; }
        public DbSet<Story_seeds> Story_Seeds { get; set; }
    }
}
