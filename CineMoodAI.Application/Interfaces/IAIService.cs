using CineMoodAI.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMoodAI.Application.Interfaces
{
    public interface IAIService
    {
        Task<RecommendationResponse> GetRecommendationAsync(string mood);
    }
}
