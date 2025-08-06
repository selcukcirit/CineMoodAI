using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMoodAI.Domain.Entities
{
    public class AppUser: IdentityUser
    {
        public string? DisplayName { get; set; }

        public ICollection<RecommendationLog> Recommendations { get; set; } = new List<RecommendationLog>();

    }
}
