using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMoodAI.Application.DTO
{
    public class RecommendationRequest
    {
        public string UserId { get; set; }
        public string Mood { get; set; } = string.Empty;
    }
}
