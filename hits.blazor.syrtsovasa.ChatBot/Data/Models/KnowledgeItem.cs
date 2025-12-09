namespace hits.blazor.syrtsovasa.ChatBot.Data.Models
{
    public class KnowledgeItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Question { get; set; } = "";
        public string Answer { get; set; } = "";
        public List<string> Keywords { get; set; } = [];
        public string Intent { get; set; } = "";
        public double Confidence { get; set; } = 1.0;
        public int UsageCount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastUsed { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        public DateTime LastUpdated { get; set; } = DateTime.Now;
        public int TrainingCount { get; set; } = 0;
        public double SuccessRate { get; set; } = 1.0;

        public void MarkUsed()
        {
            UsageCount++;
            LastUsed = DateTime.Now;
        }

        public void UpdateSuccess(bool wasSuccessful)
        {
            TrainingCount++;

            if (wasSuccessful)
            {
                SuccessRate = ((SuccessRate * (TrainingCount - 1)) + 1) / TrainingCount;
                Confidence = Math.Min(Confidence + 0.05, 1.0);
            }
            else
            {
                SuccessRate = (SuccessRate * (TrainingCount - 1)) / TrainingCount;
                Confidence = Math.Max(Confidence - 0.1, 0.1);
            }

            LastUpdated = DateTime.Now;
        }
    }
}
