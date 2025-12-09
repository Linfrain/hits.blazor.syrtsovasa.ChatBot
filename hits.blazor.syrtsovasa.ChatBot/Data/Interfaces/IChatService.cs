using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Interfaces
{
    public interface IChatService
    {
        Task SendMessageAsync(string sessionId, string userMessage);
        List<ChatMessage> GetMessages(string sessionId);
        string StartNewSession();
        Task<bool> RateMessageAsync(string messageId, bool isHelpful, string reason = "");
    }
}
