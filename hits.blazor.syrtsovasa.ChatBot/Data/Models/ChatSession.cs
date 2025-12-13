using System.ComponentModel.DataAnnotations;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Models
{
    public class ChatSession
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; }
        public DateTime StartTime { get; set; } = DateTime.Now;
        public DateTime? EndTime { get; set; }
        public List<ChatMessage> Messages { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }
}
