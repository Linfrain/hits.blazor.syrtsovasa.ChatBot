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
            Console.WriteLine(intentItems.Count + "Всего совпадений найдено");
            if (intentItems.Any())
            {
                var bestInIntent = await FindBestByKeywords(input, intentItems);
                if (bestInIntent != null && bestInIntent.Value.score > 0.5)
                {
                    Console.WriteLine("Находим и используем лучший интент" + bestInIntent);
                    await _dataService.MarkUsed(bestInIntent.Value.item);
                    return bestInIntent.Value.item;
                }
            }
            Console.WriteLine("Ищем интент во всех активных");
            // 2. Если в нужном интенте не нашли, ищем во всех активных
            var bestOverall = await FindBestByKeywords(input, allItems);
            if (bestOverall != null && bestOverall.Value.score > 0.3)
            {
                Console.WriteLine("Находим и используем лучший интент");
                await _dataService.MarkUsed(bestOverall.Value.item);
                return bestOverall.Value.item;
            }

            return null;
        }

        private Task<(KnowledgeItem item, int score)?> FindBestByKeywords(string input, List<KnowledgeItem> items)
        {
            if (items == null || !items.Any())
                return Task.FromResult<(KnowledgeItem item, int score)?>(null);

            var inputLower = input.ToLower();
            var bestItem = (item: default(KnowledgeItem), score: 0);

            foreach (var item in items)
            {
                int score = 0;

                // 1. Считаем совпадения ключевых слов
                foreach (var keyword in item.Keywords)
                {
                    if (inputLower.Contains(keyword.ToLower()))
                        score += 2; // Ключевые слова важнее
                }

                // 2. Считаем совпадения слов из вопроса
                var questionWords = item.Question.ToLower().Split(' ', ',', '.');
                foreach (var word in questionWords)
                {
                    if (word.Length > 2 && inputLower.Contains(word))
                        score += 1;
                }

                // 3. Выбираем лучший результат
                if (score > bestItem.score)
                    bestItem = (item, score);
            }

            if (bestItem.score == 0)
                return Task.FromResult<(KnowledgeItem item, int score)?>(null);

            return Task.FromResult<(KnowledgeItem item, int score)?>(bestItem!);
        }
    }
}
