using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WePlay.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public DbSet<WePlay.Models.Match> Match { get; set; } = default!;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
