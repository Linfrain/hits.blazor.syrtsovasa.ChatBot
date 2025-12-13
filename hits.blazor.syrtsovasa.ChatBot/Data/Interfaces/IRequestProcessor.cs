using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Interfaces
{
    public interface IRequestProcessor
    {
        Task<BotResponse> ProcessUserInputAsync(string userInput, string sessionId);
    }
}
