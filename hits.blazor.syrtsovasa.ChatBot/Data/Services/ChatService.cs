using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;
using System.Collections.Concurrent;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Services
{
    public class ChatService : IChatService
    {
        private readonly ConcurrentDictionary<string, List<ChatMessage>> _sessions = new();
        private readonly IRequestProcessor _requestProcessor;

        public ChatService(IRequestProcessor requestProcessor)
        {
            _requestProcessor = requestProcessor;
        }

        public string StartNewSession()
        {
            var sessionId = Guid.NewGuid().ToString();
            _sessions[sessionId] =
            [
                new()
                {
                    Id = Guid.NewGuid().ToString(),
                    Text = "Здравствуйте! Я чат-бот поддержки. Чем могу помочь?",
                    IsUserMessage = false,
                    Timestamp = DateTime.Now
                }
            ];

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

            var response = await _requestProcessor.ProcessUserInputAsync(userMessage, sessionId);

            // Добавляем ответ бота
            _sessions[sessionId].Add(new ChatMessage
            {
                Id = Guid.NewGuid().ToString(),
                Text = response.Text + response.Intent + response.Confidence,
                IsUserMessage = false,
                Timestamp = DateTime.Now,
                Intent = response.Intent,
                Confidence = response.Confidence
            });

            if (response.RequiresHumanOperator || response.Confidence <= 0.2)
            {
                _sessions[sessionId].Add(new ChatMessage
                {
                    Id = Guid.NewGuid().ToString(),
                    Text = "💡 Совет: Если нужна помощь оператора, напишите 'Оператор'",
                    IsUserMessage = false,
                    Timestamp = DateTime.Now
                });
            }
        }


        public List<ChatMessage> GetMessages(string sessionId)
        {
            return _sessions.ContainsKey(sessionId)
                ? _sessions[sessionId]
                : new List<ChatMessage>();
        }

        public async Task<bool> RateMessageAsync(string messageId, bool isHelpful, string reason = "")
        {   
            //Находим сообщение во всех сессиях
            var message = _sessions.Values.SelectMany(s => s).FirstOrDefault(m => m.Id == messageId);
            if (message == null || message.IsUserMessage)
                return false;

            //Сохраняем оценку
            message.UserRating = isHelpful;
            message.LowRatingReason = reason;

            //Находим предыдущее сообщение пользователя
            var sessionMessages = _sessions.Values.FirstOrDefault(s => s.Contains(message));

            if (sessionMessages != null)
            {
                var userMessage = sessionMessages
                    .Where(m => m.IsUserMessage && m.Timestamp < message.Timestamp)
                    .OrderByDescending(m => m.Timestamp)
                    .FirstOrDefault();

                //Если нашли - отправляем обратную связь в RequestProcessor для самообучения
                if (userMessage != null)
                {
                    await _requestProcessor.LearnFromInteractionAsync(
                        userMessage.Text,
                        message.Text,
                        isHelpful,
                        reason
                    );

                    return true;
                }
            }
            return false;
        }
    }
}

