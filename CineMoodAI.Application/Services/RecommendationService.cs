using CineMoodAI.Application.DTO;
using CineMoodAI.Application.Interfaces;
using CineMoodAI.Domain.Entities;
using CineMoodAI.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMoodAI.Application.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly IAIService _aiService;
        private readonly IRepository<RecommendationLog> _logRepo;

        public RecommendationService(IAIService aiService, IRepository<RecommendationLog> logRepo)
        {
            _aiService = aiService;
            _logRepo = logRepo;
        }

        public async Task<RecommendationResponse> GetRecommendationAsync(RecommendationRequest request)
        {
            var result = await _aiService.GetRecommendationAsync(request.Mood);

            var log = new RecommendationLog
            {
                Mood = request.Mood,
                SuggestedMovieTitle = result.Title,
                UserId = request.UserId,
                CreatedAt = DateTime.UtcNow
            };

            await _logRepo.AddAsync(log);
            await _logRepo.SaveChangesAsync();

            return new RecommendationResponse
            {
                Title = result.Title,
                Genre = result.Genre,
                Description = result.Description
            };
        }

        public Task<IEnumerable<RecommendationLog>> GetUserRecommendationHistoryAsync(int userId)
        {
            throw new NotImplementedException();
        }
    }
}
