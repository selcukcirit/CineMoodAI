using CineMoodAI.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMoodAI.Infrastructure.Data
{
    public class CineMoodAIDbContext : IdentityDbContext<AppUser>
    {
        public CineMoodAIDbContext(DbContextOptions<CineMoodAIDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<RecommendationLog> RecommendationLogs { get; set; }
    }
}
