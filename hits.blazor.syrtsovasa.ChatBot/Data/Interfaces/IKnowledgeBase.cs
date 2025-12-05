using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Interfaces
{
    public interface IKnowledgeBase
    {
        Task<BotResponse> FindBestResponseAsync(string userInput, string intent);
        Task ImproveResponseAsync(string userInput, string intent);
        Task MarkResponseAsUnhelpful(string userInput, string intent);
    }
}
