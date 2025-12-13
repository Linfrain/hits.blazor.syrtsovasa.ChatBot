using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Interfaces
{
    public interface IDataService
    {
        // KnowledgeItem методы
        Task<KnowledgeItem?> GetKnowledgeItemAsync(string id);
        Task<List<KnowledgeItem>> GetAllKnowledgeItemsAsync();
        Task<KnowledgeItem> AddKnowledgeItemAsync(KnowledgeItem item);
        Task<bool> UpdateKnowledgeItemAsync(KnowledgeItem item);
        Task<bool> UpdateKnowledgeItemRatingAsync(KnowledgeItem knowledgeItem, bool isHelpful, string feedback);
        Task MarkUsed(KnowledgeItem knowledgeItem);
        Task<bool> DeleteKnowledgeItemAsync(string id);
        Task<List<KnowledgeItem>> GetKnowledgeItemsNeedingReviewAsync();

        // ChatSession методы
        Task<ChatSession?> GetChatSessionAsync(string id);
        Task<ChatSession?> GetChatSessionByUserIdAsync(string userId);
        Task<ChatSession> CreateChatSessionAsync(string userId);
        Task<bool> UpdateChatSessionAsync(ChatSession session);
        Task<bool> DeleteChatSessionAsync(string id);

        // ChatMessage методы
        Task<ChatMessage?> GetChatMessageAsync(string id);
        Task<List<ChatMessage>> GetChatMessagesBySessionAsync(string sessionId);
        Task<ChatMessage> AddChatMessageAsync(ChatMessage message);
        Task<bool> UpdateChatMessageAsync(ChatMessage message);
        Task<bool> DeleteChatMessageAsync(string id);
    }
}
