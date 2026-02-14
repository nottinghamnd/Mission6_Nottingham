using Microsoft.EntityFrameworkCore;

namespace Mission6_Nottingham.Models
{
    public class MovieEntryContext : DbContext
    {
        public MovieEntryContext(DbContextOptions<MovieEntryContext> options) : base(options) //Constructor
        {

        }
        public DbSet<NewMovie> Movies { get; set; }
    }
}

