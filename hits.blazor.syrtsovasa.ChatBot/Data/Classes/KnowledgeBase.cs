using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Classes
{
    public class KnowledgeBase : IKnowledgeBase
    {
        public Task<BotResponse> FindBestResponseAsync(string userInput, string intent)
        {
            throw new NotImplementedException();
        }

        public Task ImproveResponseAsync(string userInput, string intent)
        {
            throw new NotImplementedException();
        }

        public Task MarkResponseAsUnhelpful(string userInput, string intent)
        {
            throw new NotImplementedException();
        }
    }
}
