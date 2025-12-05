using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Classes
{
    public class RequestProcessor : IRequestProcessor
    {
        public Task LearnFromInteractionAsync(string userInput, string botResponse, bool wasHelpful)
        {
            throw new NotImplementedException();
        }

        public Task<BotResponse> ProcessUserInputAsync(string userInput, string sessionId)
        {
            throw new NotImplementedException();
        }
    }
}
