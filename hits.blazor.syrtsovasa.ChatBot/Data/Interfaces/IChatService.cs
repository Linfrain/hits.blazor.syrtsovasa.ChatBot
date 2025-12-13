using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Interfaces
{
    public interface IChatService
    {
        Task SendMessageAsync(string sessionId, string userMessage);
        Task<List<ChatMessage>> GetMessagesAsync(string sessionId);
        Task<String> StartNewSessionAsync(string userId);
        Task<ChatSession?> GetCurrentSessionByUserAsync(string userId);
        Task<bool> RateMessageAsync(string messageId, bool isHelpful, string reason = "");
    }
}
