using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Services
{
    public class KnowledgeBase : IKnowledgeBase
    {
        private readonly List<KnowledgeItem> _items;
        private readonly IIntentAnalyzer _intentAnalyzer;

        public KnowledgeBase(IIntentAnalyzer intentAnalyzer)
        {
            _intentAnalyzer = intentAnalyzer;
            _items = InitializeDefaultItems();
        }

        private List<KnowledgeItem> InitializeDefaultItems()
        {
            return new List<KnowledgeItem>
            {
                new()
                {
                    Question = "как сбросить пароль",
                    Answer = "Для сброса пароля перейдите на страницу входа и нажмите 'Забыли пароль?'. " +
                            "На указанную почту придет письмо с инструкцией.",
                    Keywords = new List<string> { "пароль", "сбросить", "забыл", "восстановить" },
                    Intent = "password_issue",
                    Confidence = 0.95
                },
                new()
                {
                    Question = "не могу войти в аккаунт",
                    Answer = "Проверьте правильность ввода логина и пароля. Если проблема сохраняется, " +
                            "попробуйте сбросить пароль или обратитесь в поддержку.",
                    Keywords = new List<string> { "войти", "аккаунт", "логин", "не могу" },
                    Intent = "password_issue",
                    Confidence = 0.9
                },
                new()
                {
                    Question = "ошибка при оплате",
                    Answer = "Проверьте реквизиты карты, достаточность средств и попробуйте снова. " +
                            "Если ошибка повторяется, обратитесь в банк или попробуйте другой способ оплаты.",
                    Keywords = new List<string> { "оплат", "ошибка", "платеж", "карта" },
                    Intent = "payment",
                    Confidence = 0.85
                },
                new()
                {
                    Question = "проблема с оплатой",
                    Answer = "Если у вас проблемы с оплатой, проверьте: \n1) Реквизиты карты \n2) Достаточность средств \n3) Попробуйте другой способ оплаты.",
                    Keywords = new List<string> { "оплата", "проблема", "не проходит", "платеж", "карта", "деньги", "не могу оплатить" },
                    Intent = "payment",
                    Confidence = 0.85
                },
                new()
                {
                    Question = "возврат денег",
                    Answer = "Для возврата денег обратитесь в службу поддержки с номером вашего заказа. Средства возвращаются в течение 5-10 рабочих дней.",
                    Keywords = new List<string> { "возврат", "деньги", "вернуть", "оплата", "средства", "списали деньги", "сняли деньги"},
                    Intent = "payment",
                    Confidence = 0.8
                },
                new()
                {
                    Question = "привет",
                    Answer = "Здравствуйте! Я чат-бот поддержки. Чем могу помочь?",
                    Keywords = new List<string> { "привет", "здравствуйте", "добрый день" },
                    Intent = "greeting",
                    Confidence = 0.98
                },
                new()
                {
                    Question = "технические проблемы с сайтом",
                    Answer = "Опишите проблему подробнее: что именно не работает, в какой момент возникает ошибка? " +
                            "Попробуйте очистить кэш браузера или обновить страницу.",
                    Keywords = new List<string> { "не работает", "техническая", "проблема", "ошибка" },
                    Intent = "technical_problem",
                    Confidence = 0.8
                },
                new()
                {
                    Question = "сайт не работает",
                    Answer = "Если сайт не работает, попробуйте: \n1) Обновить страницу (F5) \n2) Очистить кэш браузера \n3) Проверить интернет-соединение \n4) Попробовать другой браузер.",
                    Keywords = new List<string> { "сайт", "не работает", "ошибка", "зависает", "тормозит", "не грузит", "не открывается" },
                    Intent = "technical_problem",
                    Confidence = 0.8
                },
                new()
                {
                    Question = "технические неполадки",
                    Answer = "Опишите проблему подробнее. Если проблема системная, наши специалисты уже работают над её решением.",
                    Keywords = new List<string> { "технические", "неполадки", "сломалось", "глюк", "баг", "ошибка", "проблема" },
                    Intent = "technical_problem",
                    Confidence = 0.7
                },
                new()
                {
                    Question = "как изменить данные аккаунта",
                    Answer = "Вы можете изменить данные аккаунта в личном кабинете в разделе 'Настройки профиля'.",
                    Keywords = new List<string> { "аккаунт", "изменить", "данные", "профиль", "настройки", "учетная запись" },
                    Intent = "account",
                    Confidence = 0.9
                },
                new()
                {
                    Question = "удалить аккаунт",
                    Answer = "Для удаления аккаунта обратитесь в службу поддержки с запросом на удаление.",
                    Keywords = new List<string> { "удалить", "аккаунт", "учетная запись" },
                    Intent = "account",
                    Confidence = 0.8
                },
            };
        }

        public async Task<KnowledgeItem> FindBestMatchAsync(string userInput, string intent)
        {
            if (intent == "unknown")
            {
                return null;
            }

            var input = userInput.ToLower();
            var allItems = _items.Where(item => item.IsActive).ToList();

            // 1. Сначала ищем по точному совпадению интента
            var intentItems = allItems.Where(item => item.Intent == intent).ToList();

            if (intentItems.Any())
            {
                var bestInIntent = await FindBestByKeywords(input, intentItems);
                if (bestInIntent != null && bestInIntent.Value.score > 0.5)
                {
                    bestInIntent.Value.item.MarkUsed();
                    return bestInIntent.Value.item;
                }
            }

            // 2. Если в нужном интенте не нашли, ищем во всех активных
            var bestOverall = await FindBestByKeywords(input, allItems);
            if (bestOverall != null && bestOverall.Value.score > 0.3)
            {
                bestOverall.Value.item.MarkUsed();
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

        public Task<List<KnowledgeItem>> GetRelatedItemsAsync(string intent)
        {
            var related = _items
                .Where(item => item.IsActive && item.Intent == intent)
                .OrderByDescending(item => item.UsageCount)
                .ThenByDescending(item => item.Confidence)
                .Take(5)
                .ToList();

            return Task.FromResult(related);
        }

        public Task AddOrUpdateItemAsync(KnowledgeItem item)
        {
            var existing = _items.FirstOrDefault(i => i.Id == item.Id);

            if (existing != null)
            {
                // Обновляем существующий
                existing.Question = item.Question;
                existing.Answer = item.Answer;
                existing.Keywords = item.Keywords;
                existing.Intent = item.Intent;
                existing.Confidence = item.Confidence;
                existing.IsActive = item.IsActive;
            }
            else
            {
                // Добавляем новый
                _items.Add(item);
            }

            return Task.CompletedTask;
        }

        public Task<bool> RemoveItemAsync(string id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item != null)
            {
                item.IsActive = false;
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }

        public Task<List<KnowledgeItem>> GetAllItemsAsync()
        {
            return Task.FromResult(_items.Where(i => i.IsActive).ToList());
        }

        public async Task<bool> UpdateItemFromFeedbackAsync(string question, string answer, bool wasHelpful)
        {
            var allItems = await GetAllItemsAsync();

            // Ищем похожие элементы
            var similarItems = allItems
                .Where(item => CalculateSimilarity(item.Question, question) > 0.6 ||
                              CalculateSimilarity(item.Answer, answer) > 0.7)
                .ToList();

            if (similarItems.Any())
            {
                foreach (var item in similarItems)
                {
                    item.UpdateSuccess(wasHelpful);
                }
                return true;
            }

            return false;
        }

        private double CalculateSimilarity(string text1, string text2)
        {
            // Простая реализация схожести текстов
            var words1 = text1.ToLower().Split(' ');
            var words2 = text2.ToLower().Split(' ');

            var commonWords = words1.Intersect(words2).Count();
            var totalWords = words1.Union(words2).Count();

            return totalWords > 0 ? (double)commonWords / totalWords : 0;
        }
    }
}
