using DinhCongVinhQuang_6451071061_FBAPI2.Models;
using DinhCongVinhQuang_6451071061_FBAPI2.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DinhCongVinhQuang_6451071061_FBAPI2.Controllers
{
    [ApiController]
    [Route("api/page")]
    public class PageController : ControllerBase
    {
        private readonly FacebookService _fb;

        public PageController(FacebookService fb)
        {
            _fb = fb;
        }
        // GET /api/page/{pageId}
        [HttpGet("{pageId}")]
        public async Task<IActionResult> GetPage(string pageId)
        {
            try { return Ok(await _fb.GetPageInfoAsync(pageId)); }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // GET /api/page/{pageId}/posts
        [HttpGet("{pageId}/posts")]
        public async Task<IActionResult> GetPosts(string pageId)
        {
            try { return Ok(await _fb.GetPostsAsync(pageId)); }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // POST /api/page/{pageId}/posts
        [HttpPost("{pageId}/posts")]
        public async Task<IActionResult> CreatePost(string pageId, [FromBody] CreatePostRequest request)
        {
            try { return Ok(await _fb.CreatePostAsync(pageId, request.Message)); }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // DELETE /api/page/post/{postId}
        [HttpDelete("post/{postId}")]
        public async Task<IActionResult> DeletePost(string postId)
        {
            try { return Ok(await _fb.DeletePostAsync(postId)); }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // GET /api/page/post/{postId}/comments
        [HttpGet("post/{postId}/comments")]
        public async Task<IActionResult> GetComments(string postId)
        {
            try { return Ok(await _fb.GetCommentsAsync(postId)); }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // GET /api/page/post/{postId}/likes
        [HttpGet("post/{postId}/likes")]
        public async Task<IActionResult> GetLikes(string postId)
        {
            try { return Ok(await _fb.GetLikesAsync(postId)); }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // GET /api/page/{pageId}/insights
        [HttpGet("{pageId}/insights")]
        public async Task<IActionResult> GetInsights(string pageId)
        {
            try { return Ok(await _fb.GetInsightsAsync(pageId)); }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }
    }
}
