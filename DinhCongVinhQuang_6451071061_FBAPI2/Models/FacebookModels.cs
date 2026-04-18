namespace DinhCongVinhQuang_6451071061_FBAPI2.Models
{
    public class CreatePostRequest
    {
        public string Message { get; set; } = string.Empty;
    }

    public class FacebookError
    {
        public FacebookErrorDetail? Error { get; set; }
    }

    public class FacebookErrorDetail
    {
        public string? Message { get; set; }
        public int Code { get; set; }
    }
}
