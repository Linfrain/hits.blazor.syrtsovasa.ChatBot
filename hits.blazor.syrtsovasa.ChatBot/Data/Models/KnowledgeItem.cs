using System.ComponentModel.DataAnnotations;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Models
{
    public class KnowledgeItem
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Question { get; set; } = "";
        public string Answer { get; set; } = "";
        public List<string> Keywords { get; set; } = [];
        public string Intent { get; set; } = "";
        public double Confidence { get; set; } = 1.0;

        public bool IsActive { get; set; } = true;
        //Поля для самообучения
        public int UsageCount { get; set; } = 0;
        public int PositiveRatings { get; set; } = 0;
        public int NegativeRatings { get; set; } = 0;
        public string LastNegativeReason { get; set; } = "";
        public DateTime LastUsed { get; set; } = DateTime.Now;

        public bool NeedsReview => Confidence < 0.3 || NegativeRatings > 0;

    }
}
