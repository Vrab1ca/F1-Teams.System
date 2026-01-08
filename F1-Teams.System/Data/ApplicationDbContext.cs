using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using F1_Teams.System.Models;

namespace F1_Teams.System.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<F1_Teams.System.Models.Formula1> Formula1 { get; set; } = default!;
    }
}
