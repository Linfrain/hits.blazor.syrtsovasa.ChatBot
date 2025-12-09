namespace hits.blazor.syrtsovasa.ChatBot.Data.Interfaces
{
    public interface IIntentAnalyzer
    {
        Task<string> AnalyzeIntentAsync(string userInput);
        Task<List<string>> ExtractKeywordsAsync(string userInput);
        Task<double> CalculateConfidenceAsync(string userInput, string intent);
    }
}
