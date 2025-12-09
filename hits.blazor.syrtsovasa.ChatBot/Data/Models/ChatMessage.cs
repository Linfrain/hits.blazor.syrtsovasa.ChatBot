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
        public string Intent { get; set; }
        public double Confidence { get; set; }

        // Оценка пользователя (null - не оценено, true - лайк, false - дизлайк)
        public bool? UserRating { get; set; }
        // Причина низкой оценки (если дизлайк)
        public string LowRatingReason { get; set; } = "";
    }

}
