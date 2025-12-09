using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Services
{
    public class RequestProcessor : IRequestProcessor
    {
        private readonly IIntentAnalyzer _intentAnalyzer;
        private readonly IKnowledgeBase _knowledgeBase;

        public RequestProcessor(IIntentAnalyzer intentAnalyzer, IKnowledgeBase knowledgeBase)
        {
            _intentAnalyzer = intentAnalyzer;
            _knowledgeBase = knowledgeBase;
        }

        public async Task<BotResponse> ProcessUserInputAsync(string userInput, string sessionId)
        {
            // 1. Анализируем намерение
            var intent = await _intentAnalyzer.AnalyzeIntentAsync(userInput);

            // 2. Рассчитываем уверенность
            var confidence = await _intentAnalyzer.CalculateConfidenceAsync(userInput, intent);

            // 3. Если интент unknown или уверенность низкая, проверяем вручную
            if (intent == "unknown" || confidence < 0.3)
            {
                // Пробуем определить интент вручную по ключевым словам
                var manualIntent = DetermineIntentManually(userInput);
                if (manualIntent != "unknown")
                {
                    intent = manualIntent;
                    confidence = 0.7; // Повышаем уверенность для ручного определения
                    Console.WriteLine($"   Ручное определение: {intent}");
                }
            }

            // 4. Извлекаем ключевые слова
            var keywords = await _intentAnalyzer.ExtractKeywordsAsync(userInput);

            // 5. Ищем ответ в базе знаний
            var knowledgeItem = await _knowledgeBase.FindBestMatchAsync(userInput, intent);


            BotResponse response;

            if (knowledgeItem != null)
            {
                // Нашли в базе знаний
                response = new BotResponse
                {
                    Text = knowledgeItem.Answer,
                    Intent = intent,
                    Confidence = Math.Min(knowledgeItem.Confidence + confidence * 0.2, 1.0),
                    SuggestedQuestions = await GetSuggestedQuestions(intent)
                };
            }
            else
            {
                // Генерируем общий ответ
                response = GenerateGeneralResponse(userInput, intent, confidence);
            }

            return response;
        }

        private string DetermineIntentManually(string userInput)
        {
            var input = userInput.ToLower();

            // Проверяем ключевые слова для каждого интента
            if (input.Contains("оплат") || input.Contains("плат") || input.Contains("деньг"))
                return "payment";

            if (input.Contains("ошибк") || input.Contains("не работ") || input.Contains("проблем") || input.Contains("слом"))
                return "technical_problem";

            if (input.Contains("парол") || input.Contains("войти") || input.Contains("логин"))
                return "password_issue";

            if (input.Contains("привет") || input.Contains("здравствуй"))
                return "greeting";

            return "unknown";
        }

        private BotResponse GenerateGeneralResponse(string userInput, string intent, double confidence)
        {
            return intent switch
            {
                "greeting" => new BotResponse
                {
                    Text = "Здравствуйте! Рад вас видеть. Чем могу помочь?",
                    Intent = intent,
                    Confidence = 0.9
                },
                "password_issue" => new BotResponse
                {
                    Text = "По вопросам доступа к аккаунту рекомендую:\n" +
                           "• Проверить правильность ввода логина/пароля\n" +
                           "• Использовать функцию 'Забыли пароль?'\n" +
                           "• Обратиться в службу поддержки",
                    Intent = intent,
                    Confidence = 0.8
                },
                "technical_problem" => new BotResponse
                {
                    Text = "Для решения технических проблем:\n" +
                           "• Обновите страницу (F5)\n" +
                           "• Очистите кэш браузера\n" +
                           "• Попробуйте другой браузер\n" +
                           "• Проверьте интернет-соединение",
                    Intent = intent,
                    Confidence = 0.75
                },
                "payment" => new BotResponse
                {
                    Text = "По вопросам оплаты:\n" +
                           "• Проверьте реквизиты карты\n" +
                           "• Убедитесь в достаточности средств\n" +
                           "• Попробуйте другой способ оплаты\n" +
                           "• Обратитесь в банк для проверки",
                    Intent = intent,
                    Confidence = 0.8
                },
                "account" => new BotResponse
                {
                    Text = "По вопросам аккаунта:\n" +
                           "• Изменить данные можно в настройках профиля\n" +
                           "• Для удаления аккаунта обратитесь в поддержку\n" +
                           "• Регистрация доступна на главной странице",
                    Intent = intent,
                    Confidence = 0.7
                },
                "goodbye" => new BotResponse
                {
                    Text = "Спасибо за обращение! Буду рад помочь снова.",
                    Intent = intent,
                    Confidence = 0.95
                },
                _ => new BotResponse
                {
                    Text = "Я не совсем понял ваш вопрос. Можете переформулировать его более подробно?",
                    Intent = "unknown",
                    Confidence = 0.2
                }
            };
        }
        

        private async Task<List<string>> GetSuggestedQuestions(string intent)
        {
            var relatedItems = await _knowledgeBase.GetRelatedItemsAsync(intent);
            return relatedItems
                .Take(3)
                .Select(item => item.Question)
                .ToList();
        }

        public async Task LearnFromInteractionAsync(string userInput, string botResponse, bool wasHelpful, string feedback = "")
        {
            if (wasHelpful)
            {
                // Если ответ был полезен, увеличиваем уверенность в соответствующем ответе в базе знаний
                var keywords = await _intentAnalyzer.ExtractKeywordsAsync(userInput);
                var intent = await _intentAnalyzer.AnalyzeIntentAsync(userInput);

                var relatedItems = await _knowledgeBase.GetAllItemsAsync();
                var bestMatch = relatedItems
                    .Where(item => item.Intent == intent && item.Answer.Contains(botResponse))
                    .FirstOrDefault();

                if (bestMatch != null)
                {
                    // Увеличиваем уверенность и счетчик использования
                    bestMatch.Confidence = Math.Min(bestMatch.Confidence + 0.1, 1.0);
                    bestMatch.UsageCount += 1;
                }
            }
            else
            {
                // Если ответ не был полезен, анализируем почему
                // Можно добавить логику для улучшения ответов в будущем
                // Например, сохранить этот случай для анализа
            }
        }
    }
}
