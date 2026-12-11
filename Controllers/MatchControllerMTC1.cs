using InternLink.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InternLink.Api.Controllers
{
    // Module 5: Skill-Match score (overlap of the student's skills with the posting's required skills)
    // Only a logged-in Student can call this, and only for their own profile:
    // the student id is read from the JWT, never from the URL, so one user cannot read another user's skills.
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Student")]
    public class MatchControllerMTC1 : ControllerBase
    {
        private readonly ISkillMatchServiceSMS1 _matchService;

        public MatchControllerMTC1(ISkillMatchServiceSMS1 matchService)
        {
            _matchService = matchService;
        }

        // GET /api/MatchControllerMTC1/3 — logged-in student's match % for Job Posting 3
        [HttpGet("{jobPostingId}")]
        public async Task<IActionResult> GetMatch(int jobPostingId)
        {
            try
            {
                var studentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var result = await _matchService.CalculateMatchAsync(studentUserId, jobPostingId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
