using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Services
{
    public class RequestProcessor : IRequestProcessor
    {
        private readonly IIntentAnalyzer _intentAnalyzer;
        private readonly IKnowledgeBase _knowledgeBase;
        private readonly IDataService _dataService;

        public RequestProcessor(IIntentAnalyzer intentAnalyzer, IKnowledgeBase knowledgeBase, IDataService dataService)
        {
            _intentAnalyzer = intentAnalyzer;
            _knowledgeBase = knowledgeBase;
            _dataService = dataService;
        }

        public async Task<BotResponse> ProcessUserInputAsync(string userInput, string sessionId)
        {
            Console.WriteLine($" RequestProcessor: обработка запроса '{userInput}'");
            //1. Анализируем намерение
            var intent = await _intentAnalyzer.AnalyzeIntentAsync(userInput);
            Console.WriteLine($" интент '{intent}'");
            //2. Рассчитываем уверенность
            var confidence = await _intentAnalyzer.CalculateConfidenceAsync(userInput, intent);
            Console.WriteLine($" уверенность '{confidence}'");

            //3. Если интент unknown или уверенность низкая, проверяем вручную
            if (intent == "unknown" || confidence < 0.3)
            {
                Console.WriteLine("Ручная проверка");
                // Пробуем сделать это по ключевым словам
                var manualIntent = DetermineIntentManually(userInput);
                Console.WriteLine($"ручной интент '{manualIntent}'");
                if (manualIntent != "unknown")
                {
                    intent = manualIntent;
                    confidence = 0.7; // Повышаем уверенность для ручного определения
                }
            }

            Console.WriteLine("Поиск в базе знаний...");
            //4. Ищем ответ в базе знаний
            var knowledgeItem = await _knowledgeBase.FindBestMatchAsync(userInput, intent);
            Console.WriteLine("knowledgeItem" + knowledgeItem);
            BotResponse response;

            if (knowledgeItem != null)
            {
                //5. Нашли в базе знаний
                response = new BotResponse
                {
                    Text = knowledgeItem.Answer,
                    Intent = intent,
                    Confidence = Math.Min(knowledgeItem.Confidence + confidence * 0.2, 1.0),
                };
                Console.WriteLine($"✅ Найден ответ:");
            }
            else
            {
                Console.WriteLine("❌ В базе знаний не найден подходящий ответ");
                //5. Не нашли в базе и генерируем общий ответ
                response = GenerateGeneralResponse(userInput, intent, confidence);
            }

            return response;
        }

        private string DetermineIntentManually(string userInput)
        {
            var input = userInput.ToLower();

            //Проверяем ключевые слова для каждого интента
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
                "hotline" => new BotResponse
                {
                    Text = "Номер горячей линии 890-890.",
                    Intent = intent,
                    Confidence = 0.95
                },
                "operator" => new BotResponse
                {
                    Text = "Все операторы заняты.",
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
    }
}
