using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Interfaces
{
    public interface IKnowledgeBase
    {
        Task<KnowledgeItem> FindBestMatchAsync(string userInput, string intent);
        Task<List<KnowledgeItem>> GetRelatedItemsAsync(string intent);
        Task AddOrUpdateItemAsync(KnowledgeItem item);
        Task<bool> RemoveItemAsync(string id);
        Task<List<KnowledgeItem>> GetAllItemsAsync();
    }
}
