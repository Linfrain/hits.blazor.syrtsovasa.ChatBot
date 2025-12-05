namespace hits.blazor.syrtsovasa.ChatBot.Data.Models
{
    public class User
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "Гость";
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public List<ChatSession> Sessions { get; set; } = new();
    }
}
