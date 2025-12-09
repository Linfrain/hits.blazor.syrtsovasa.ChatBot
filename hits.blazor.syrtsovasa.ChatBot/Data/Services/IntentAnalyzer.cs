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
                    "доброго времени суток", "приветствую"
                }
            },
            {
                "password_issue",
                new List<string>
                {
                    "парол", "войти", "логин", "авторизаци", "сбросить пароль",
                    "забыл", "восстановить пароль", "доступ", "сменить пароль"
                }
            },
            {
                "technical_problem",
                new List<string>
                {
                    "ошибка", "сайт не работает", "не работает сайт", "глюк", "баг", "сломалось", "зависает",
                    "медленно", "тормозит", "проблема", "не грузит", "вылетает", "сайт",
                    "техническ", "сайт", "лагает", "тормоз", "не открывается", "не запускается"
                }
            },
            {
                "payment",
                new List<string>
                {
                    "оплат", "платеж", "деньги", "стоимость", "цен", "тариф", "заказ",
                    "подписк", "списани", "возврат", "денег", "купить", "покупк",
                    "стоит", "сколько стоит", "оплатить", "не проходит оплата", 
                    "отмена оплаты", "деньги не вернули", "создать аккаунт",
                    "удаление аккаунта", "изменение данных"
                }
            },
            {
                "account",
                new List<string>
                {
                    "аккаунт", "профиль", "настройки", "удалить", "изменить",
                    "данные", "личный кабинет", "регистрация"
                }
            },
            {
                "goodbye",
                new List<string>
                {
                    "пока", "спасибо", "до свидания", "всего доброго",
                    "до встречи", "благодарю", "всего хорошего"
                }
            }
        };

        public Task<string> AnalyzeIntentAsync(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return Task.FromResult("unknown");

            var input = userInput.ToLower().Trim();
            var scores = new Dictionary<string, double>();

            foreach (var intent in _intentPatterns)
            {
                double score = 0;
                foreach (var keyword in intent.Value)
                {
                    if (input.Contains(keyword))
                    {
                        score += 1.0;
                        // Увеличиваем вес для более точных совпадений
                        if (keyword.Length > 5) score += 0.5;
                        // Бонус за точное слово (с пробелами вокруг)
                        if (Regex.IsMatch(input, $@"\b{keyword}\b"))
                            score += 0.3;
                    }
                }

                if (score > 0)
                {
                    // Нормализуем и повышаем порог
                    score = score / Math.Max(intent.Value.Count, 5);

                    // Учитываем длину запроса
                    if (input.Length < 10) score *= 0.7; // Короткие запросы менее надежны

                    scores[intent.Key] = score;
                }
            }

            if (scores.Any())
            {
                var bestIntent = scores.OrderByDescending(x => x.Value).First();
                // Повышаем порог до 0.2 (было 0.1)
                return Task.FromResult(bestIntent.Value > 0.2 ? bestIntent.Key : "unknown");
            }

            return Task.FromResult("unknown");
        }

        public Task<double> CalculateConfidenceAsync(string userInput, string intent)
        {
            if (string.IsNullOrWhiteSpace(userInput) || !_intentPatterns.ContainsKey(intent))
                return Task.FromResult(0.0);

            var input = userInput.ToLower();
            var relevantKeywords = _intentPatterns[intent];
            var foundKeywords = relevantKeywords.Count(keyword => input.Contains(keyword));

            if (foundKeywords == 0) return Task.FromResult(0.0);

            // Чем больше ключевых слов найдено, тем выше уверенность
            var confidence = Math.Min(foundKeywords * 0.3, 0.9);

            // Учитываем длину запроса
            if (input.Length > 50) confidence += 0.1;

            return Task.FromResult(Math.Min(confidence, 1.0));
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
