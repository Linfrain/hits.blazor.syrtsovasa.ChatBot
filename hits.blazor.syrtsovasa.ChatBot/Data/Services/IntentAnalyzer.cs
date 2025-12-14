using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using System.Text.RegularExpressions;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Services
{
    public class IntentAnalyzer : IIntentAnalyzer
    {
        private readonly Dictionary<string, List<string>> _intentPatterns = new()
        {
            {
                "greeting",
                new List<string>
                {
                    "привет", "здравствуйте", "добрый день", "доброе утро", "добрый вечер",
                    "доброго времени суток", "приветствую", "доброго"
                }
            },
            {
                "password_issue",
                new List<string>
                {
                    "пароль", "парол", "войти", "логин", "авторизаци", "сбросить",
                    "забыл", "восстановить", "доступ", "сменить", "войти в систему",
                    "не могу войти", "проблемы с входом", "заблокирован"
                }
            },
            {
                "hotline",
                new List<string>
                {
                    "горячая линия", "горячую линию", "номер горячей линии", "горячей линии", "номер компании",
                    "телефон компании","телефон","номер телефона"
                }
            },
            {
                "technical_problem",
                new List<string>
                {
                    "ошибка", "не работает", "глюк", "баг", "сломалось", "зависает",
                    "медленно", "тормозит", "не грузит", "вылетает",
                    "сайт", "техническ", "лагает", "тормоз", "не открывается",
                    "не запускается", "проблемы с сайтом", "технические проблемы",
                    "ошибка на сайте", "сайт не грузит", "сайт не открывается"
                }
            },
            {
                "payment",
                new List<string>
                {
                    "оплат", "оплата", "платеж", "деньги", "стоимость", "цен", "тариф", "заказ",
                    "подписк", "списани", "возврат", "денег", "купить", "покупк",
                    "стоит", "сколько стоит", "оплатить", "не проходит",
                    "отмена", "вернуть", "заказ", "заказа", "биллинг", "счет"
                }
            },
            {
                "account",
                new List<string>
                {
                    "аккаунт", "профиль", "настройки", "удалить", "изменить",
                    "данные", "личный кабинет", "регистрация", "учетная запись",
                    "профиля", "аккаунта", "удаления", "изменения"
                }
            },
            {
                "operator",
                new List<string>
                {
                    "свяжите", "свяжи", "соедините", "соедини", "оператор",
                    "диспетчер", "человек", "живой", "специалист", "помощь оператора"
                }
            },
            {
                "goodbye",
                new List<string>
                {
                    "пока", "спасибо", "до свидания", "всего доброго",
                    "до встречи", "благодарю", "всего хорошего", "всего",
                    "спасибо большое", "до связи"
                }
            }
        };

        public Task<string> AnalyzeIntentAsync(string userInput)
        {
            Console.WriteLine($"Анализ запроса: '{userInput}'");

            if (string.IsNullOrWhiteSpace(userInput))
                return Task.FromResult("unknown");

            var input = userInput.ToLower().Trim();
            var intentScores = new Dictionary<string, int>();

            foreach (var intent in _intentPatterns)
            {
                int score = 0;

                foreach (var keyword in intent.Value)
                {
                    //Простой поиск подстроки
                    if (input.Contains(keyword))
                    {
                        score++;
                        Console.WriteLine($"   Найдено ключевое слово '{keyword}' для интента '{intent.Key}'");

                        //Бонус за точное совпадение
                        if (Regex.IsMatch(input, $@"\b{keyword}\b"))
                        {
                            score++;
                            Console.WriteLine($"   Точное совпадение для '{keyword}'");
                        }
                    }
                }

                if (score > 0)
                {
                    intentScores[intent.Key] = score;
                    Console.WriteLine($"   Интент '{intent.Key}' набрал {score} очков");
                }
            }

            if (intentScores.Any())
            {
                var bestIntent = intentScores.OrderByDescending(x => x.Value).First();
                Console.WriteLine($"   Лучший интент: '{bestIntent.Key}' с {bestIntent.Value} очками");

                //Порог очень низкий - достаточно хотя бы 1 совпадения
                if (bestIntent.Value >= 1)
                {
                    return Task.FromResult(bestIntent.Key);
                }
            }

            Console.WriteLine($"Не удалось определить интент");
            return Task.FromResult("unknown");
        }

        public Task<double> CalculateConfidenceAsync(string userInput, string intent)
        {
            if (string.IsNullOrWhiteSpace(userInput) || intent == "unknown")
                return Task.FromResult(0.0);

            var input = userInput.ToLower();

            if (!_intentPatterns.ContainsKey(intent))
                return Task.FromResult(0.0);

            var keywords = _intentPatterns[intent];
            var foundKeywords = 0;

            foreach (var keyword in keywords)
            {
                if (input.Contains(keyword))
                    foundKeywords++;
            }

            if (foundKeywords == 0)
                return Task.FromResult(0.0);

            //Чем больше ключевых слов, тем выше уверенность
            var confidence = Math.Min(foundKeywords * 0.3, 0.9);

            //Бонус за длинные запросы с несколькими ключевыми словами
            if (foundKeywords >= 2)
                confidence += 0.1;

            return Task.FromResult(confidence);
        }

        public Task<List<string>> ExtractKeywordsAsync(string userInput)
        {
            var keywords = new List<string>();
            var input = userInput.ToLower();

            foreach (var intent in _intentPatterns)
            {
                foreach (var keyword in intent.Value)
                {
                    if (input.Contains(keyword) && !keywords.Contains(keyword))
                    {
                        keywords.Add(keyword);
                    }
                }
            }

            return Task.FromResult(keywords);
        }
    }
}
