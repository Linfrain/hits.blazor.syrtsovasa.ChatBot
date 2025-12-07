using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;
using System.Collections.Concurrent;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Services
{
    public class ChatService : IChatService
    {
        private readonly ConcurrentDictionary<string, List<ChatMessage>> _sessions = new();

        public string StartNewSession()
        {
            var sessionId = Guid.NewGuid().ToString();
            var messages = new List<ChatMessage>
            {
                new()
                {
                    Id = Guid.NewGuid().ToString(),
                    Text = "Здравствуйте! Я чат-бот поддержки. Чем могу помочь?",
                    IsUserMessage = false,
                    Timestamp = DateTime.Now
                }
            };

            _sessions[sessionId] = messages;
            return sessionId;
        }

        public async Task SendMessageAsync(string sessionId, string userMessage)
        {
            if (!_sessions.ContainsKey(sessionId))
                return;

            // Добавляем сообщение пользователя
            _sessions[sessionId].Add(new ChatMessage
            {
                Id = Guid.NewGuid().ToString(),
                Text = userMessage,
                IsUserMessage = true,
                Timestamp = DateTime.Now
            });

            // Имитируем задержку ответа бота
            await Task.Delay(800);

            // Добавляем ответ бота
            _sessions[sessionId].Add(new ChatMessage
            {
                Id = Guid.NewGuid().ToString(),
                Text = GetBotResponse(userMessage),
                IsUserMessage = false,
                Timestamp = DateTime.Now
            });
        }

        private string GetBotResponse(string userMessage)
        {
            var lowerMessage = userMessage.ToLower();

            return lowerMessage switch
            {
                string s when s.Contains("привет") || s.Contains("здравствуйте")
                    => "Привет! Как я могу помочь вам сегодня?",
                string s when s.Contains("парол")
                    => "Для сброса пароля перейдите на страницу входа и нажмите 'Забыли пароль?'",
                string s when s.Contains("оплат") || s.Contains("деньги")
                    => "Проблемы с оплатой можно решить через личный кабинет в разделе 'Платежи'",
                string s when s.Contains("ошибк") || s.Contains("не работает")
                    => "Опишите проблему подробнее, и я постараюсь помочь",
                _ => "Я не совсем понял ваш вопрос. Можете переформулировать?"
            };
        }

        public List<ChatMessage> GetMessages(string sessionId)
        {
            return _sessions.ContainsKey(sessionId)
                ? _sessions[sessionId]
                : new List<ChatMessage>();
        }
    }
}
