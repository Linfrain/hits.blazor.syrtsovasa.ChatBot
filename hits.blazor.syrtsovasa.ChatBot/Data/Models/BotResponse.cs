namespace hits.blazor.syrtsovasa.ChatBot.Data.Models
{
    public class BotResponse
    {
        public string Text { get; set; }
        public string Intent { get; set; }
        public double Confidence { get; set; }
        public bool RequiresHumanOperator { get; set; }
        public string? SourceKnowledgeItemId { get; set; }

        public bool IsFromKnowledgeBase => !string.IsNullOrEmpty(SourceKnowledgeItemId);
    }
}
