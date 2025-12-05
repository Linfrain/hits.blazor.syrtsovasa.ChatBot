namespace hits.blazor.syrtsovasa.ChatBot.Data.Models
{
    public class ChatMessage
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string SessionId { get; set; }
        public string UserId { get; set; }
        public string Text { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsUserMessage { get; set; }
        public string Intent { get; set; } // Для анализа намерений
        public double Confidence { get; set; } // Уверенность ответа
    }

}
