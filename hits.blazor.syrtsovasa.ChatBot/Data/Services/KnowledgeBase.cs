using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Services
{
    public class KnowledgeBase : IKnowledgeBase
    {
        private readonly IDataService _dataService;

        public KnowledgeBase(IDataService dataService)
        {
            _dataService = dataService;
        }

        public async Task<KnowledgeItem> FindBestMatchAsync(string userInput, string intent)
        {
            if (intent == "unknown")
            {
                return null;
            }
            var input = userInput.ToLower();
            Console.WriteLine("Получение всех итемов активных");
            var allItems = await _dataService.GetAllKnowledgeItemsAsync();

            // 1. Сначала ищем по точному совпадению интента
            Console.WriteLine("Ищем совпадение по интенту");
            var intentItems = allItems.Where(item => item.Intent == intent).ToList();

            if (intentItems.Any())
            {
                var bestInIntent = await FindBestByKeywords(input, intentItems);
                if (bestInIntent != null && bestInIntent.Value.score > 0.5)
                {
                    Console.WriteLine("Находим и используем лучший интент");
                    await _dataService.MarkUsed(bestInIntent.Value.item);
                    return bestInIntent.Value.item;
                }
            }
            Console.WriteLine("Ищем интент во всех активных");
            // 2. Если в нужном интенте не нашли, ищем во всех активных
            var bestOverall = await FindBestByKeywords(input, allItems);
            if (bestOverall != null && bestOverall.Value.score > 0.3)
            {
                Console.WriteLine("Находим и используем лучший интент 22");
                await _dataService.MarkUsed(bestOverall.Value.item);
                return bestOverall.Value.item;
            }

            return null;
        }

        private Task<(KnowledgeItem item, double score)?> FindBestByKeywords(string input, List<KnowledgeItem> items)
        {
            var scoredItems = new List<(KnowledgeItem item, double score)>();

            foreach (var item in items)
            {
                double score = 0;

                // Счет по ключевым словам
                foreach (var keyword in item.Keywords)
                {
                    if (input.Contains(keyword))
                    {
                        score += 1.0;
                        // Длинные ключевые слова важнее
                        if (keyword.Length > 4) score += 0.5;
                    }
                }

                // Бонус за совпадение слов из вопроса
                var questionWords = item.Question.ToLower().Split(' ', ',', '.');
                foreach (var word in questionWords)
                {
                    if (word.Length > 3 && input.Contains(word))
                        score += 0.3;
                }

                // Учитываем частоту использования
                score += Math.Log(item.UsageCount + 1) * 0.1;

                // Учитываем уверенность в ответе
                score += item.Confidence * 0.3;

                if (score > 0)
                    scoredItems.Add((item, score));
            }

            if (!scoredItems.Any())
                return Task.FromResult<(KnowledgeItem item, double score)?>(null);

            var best = scoredItems.OrderByDescending(x => x.score).First();
            return Task.FromResult<(KnowledgeItem item, double score)?>(best);
        }
    }
}
