using CineMoodAI.Application.DTO;
using CineMoodAI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMoodAI.Application.Interfaces
{
    public interface IRecommendationService
    {
        Task<RecommendationResponse> GetRecommendationAsync(RecommendationRequest request);

        Task<IEnumerable<RecommendationLog>> GetUserRecommendationHistoryAsync(int userId);
    }
}
