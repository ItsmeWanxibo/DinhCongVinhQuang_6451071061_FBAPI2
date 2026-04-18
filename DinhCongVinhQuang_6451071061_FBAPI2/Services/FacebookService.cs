using System.Text.Json;
namespace DinhCongVinhQuang_6451071061_FBAPI2.Services

{
    public class FacebookService
    {
        private readonly HttpClient _httpClient;
        private readonly string _token;
        private readonly string _baseUrl;

        public FacebookService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _token = config["Facebook:PageAccessToken"]!;
            _baseUrl = $"https://graph.facebook.com/{config["Facebook:ApiVersion"]}";
        }

        // GET thông tin page
        public async Task<JsonElement> GetPageInfoAsync(string pageId)
        {
            var url = $"{_baseUrl}/{pageId}?fields=id,name,fan_count,followers_count&access_token={_token}";
            return await GetJsonAsync(url);
        }

        // GET danh sách bài đăng
        public async Task<JsonElement> GetPostsAsync(string pageId)
        {
            var url = $"{_baseUrl}/{pageId}/posts?fields=id,message,created_time&access_token={_token}";
            return await GetJsonAsync(url);
        }

        // POST đăng bài mới
        public async Task<JsonElement> CreatePostAsync(string pageId, string message)
        {
            var url = $"{_baseUrl}/{pageId}/feed?message={Uri.EscapeDataString(message)}&access_token={_token}";
            var response = await _httpClient.PostAsync(url, null);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<JsonElement>(content);
        }

        // DELETE xóa bài
        public async Task<JsonElement> DeletePostAsync(string postId)
        {
            var url = $"{_baseUrl}/{postId}?access_token={_token}";
            var response = await _httpClient.DeleteAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<JsonElement>(content);
        }

        // GET comments
        public async Task<JsonElement> GetCommentsAsync(string postId)
        {
            var url = $"{_baseUrl}/{postId}/comments?fields=id,message,from,created_time&access_token={_token}";
            return await GetJsonAsync(url);
        }

        // GET likes
        public async Task<JsonElement> GetLikesAsync(string postId)
        {
            var url = $"{_baseUrl}/{postId}/likes?summary=true&access_token={_token}";
            return await GetJsonAsync(url);
        }

        // GET insights
        public async Task<JsonElement> GetInsightsAsync(string pageId)
        {
            var url = $"{_baseUrl}/{pageId}/insights?metric=page_impressions,page_engaged_users,page_fans&period=day&access_token={_token}";
            return await GetJsonAsync(url);
        }

        private async Task<JsonElement> GetJsonAsync(string url)
        {
            var response = await _httpClient.GetStringAsync(url);
            return JsonSerializer.Deserialize<JsonElement>(response);
        }
    }
}
