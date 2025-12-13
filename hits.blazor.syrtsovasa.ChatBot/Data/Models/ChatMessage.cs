using System.ComponentModel.DataAnnotations;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Models
{
    public class ChatMessage
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string SessionId { get; set; }
        public string Text { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsUserMessage { get; set; }
        public bool IsSystemMessage { get; set; }
        public string? SourceKnowledgeItemId { get; set; }

        // Оценка пользователя (null - не оценено, true - лайк, false - дизлайк)
        public bool? UserRating { get; set; }
    }

}
