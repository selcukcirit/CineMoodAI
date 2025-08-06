using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMoodAI.Domain.Entities
{
    public class RecommendationLog
    {
        public int Id { get; set; }
        public string Mood { get; set; }
        public string SuggestedMovieTitle { get; set; }
        public string UserId { get; set; }

        public AppUser User { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}
