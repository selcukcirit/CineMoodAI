using CineMoodAI.Application.DTO;
using CineMoodAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CineMoodAI.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RecommendationController : ControllerBase
    {
        private readonly IRecommendationService _recommendationService;

        public RecommendationController(IRecommendationService recommendationService)
        {
            _recommendationService = recommendationService;
        }

        [HttpPost]
        public async Task<IActionResult> GetRecommendation([FromBody] MoodRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var recommendationRequest = new RecommendationRequest
            {
                UserId = userId,
                Mood = request.Mood
            };

            var recommendation = await _recommendationService.GetRecommendationAsync(recommendationRequest);
            return Ok(recommendation);
        }
    }
}
