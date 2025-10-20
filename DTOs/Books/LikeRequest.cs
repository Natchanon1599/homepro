namespace BookAPI.DTOs.Books
{
    public class LikeRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string BookId { get; set; } = string.Empty;
    }
}
