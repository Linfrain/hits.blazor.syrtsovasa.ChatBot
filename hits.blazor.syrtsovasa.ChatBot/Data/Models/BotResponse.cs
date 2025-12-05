namespace hits.blazor.syrtsovasa.ChatBot.Data.Models
{
    public class BotResponse
    {
        public string Text { get; set; }
        public List<string> SuggestedQuestions { get; set; } = new();
        public bool RequiresHumanOperator { get; set; }
        public string Intent { get; set; }
        public double Confidence { get; set; }
    }
}
