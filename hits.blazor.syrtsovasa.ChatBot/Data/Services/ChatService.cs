using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;
using System.Collections.Concurrent;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Services
{
    public class ChatService : IChatService
    {
        private readonly IRequestProcessor _requestProcessor;
        private readonly IDataService _dataService;

        public ChatService(IRequestProcessor requestProcessor, IDataService dataService)
        {
            _requestProcessor = requestProcessor;
            _dataService = dataService;
        }

        public async Task<String> StartNewSessionAsync(string userId)
        {
            var session = await _dataService.CreateChatSessionAsync(userId);
            var welcomeMessage = new ChatMessage
            {
                Id = Guid.NewGuid().ToString(),
                Text = "Здравствуйте! Я чат-бот поддержки. Чем могу помочь?",
                IsUserMessage = false,
                Timestamp = DateTime.Now,
                IsSystemMessage = true
            };

            await _dataService.AddChatMessageAsync(welcomeMessage);
            return session.Id;
        }

        public async Task<ChatSession?> GetCurrentSessionByUserAsync(string currentUserId)
        {
            return await _dataService.GetChatSessionByUserIdAsync(currentUserId);
        }

        public async Task SendMessageAsync(string sessionId, string messageText)
        {
            //Сохраняем сообщение пользовател
            var userMessage = new ChatMessage
            {
                SessionId = sessionId,
                Text = messageText,
                IsUserMessage = true,
                Timestamp = DateTime.Now
            };
            await _dataService.AddChatMessageAsync(userMessage);
            Console.WriteLine("✅ Сообщение пользователя сохранено");

            //Имитируем задержку бота и обрабатываем запрос
            await Task.Delay(800);

            var botResponse = await _requestProcessor.ProcessUserInputAsync(messageText, sessionId);
            Console.WriteLine($"✅ Ответ от RequestProcessor получен: '{botResponse.Text.Substring(0, Math.Min(50, botResponse.Text.Length))}...'");

            Console.WriteLine("💾 Сохранение ответа бота...");
            //Сохраняем ответ бота
            var botMessage = new ChatMessage
            {
                SessionId = sessionId,
                Text = botResponse.Text,
                IsUserMessage = false,
                Timestamp = DateTime.Now,
                SourceKnowledgeItemId = botResponse.SourceKnowledgeItemId
            };
            await _dataService.AddChatMessageAsync(botMessage);
            Console.WriteLine("✅ Ответ бота сохранен");

            //if (botResponse.RequiresHumanOperator || botResponse.Confidence <= 0.2)
            //{
            //    _sessions[sessionId].Add(new ChatMessage
            //    {
            //        Id = Guid.NewGuid().ToString(),
            //        Text = "💡 Совет: Если нужна помощь оператора, напишите 'Оператор'",
            //        IsUserMessage = false,
            //        IsSystemMessage = true,
            //        Timestamp = DateTime.Now
            //    });
            //}
        }


        public async Task<List<ChatMessage>> GetMessagesAsync(string sessionId)
        {
            return await _dataService.GetChatMessagesBySessionAsync(sessionId);
        }

        public async Task<bool> RateMessageAsync(string messageId, bool isHelpful, string feedback = "")
        {
            var message = await _dataService.GetChatMessageAsync(messageId);
            if (message == null || message.IsUserMessage) return false;

            // Обновляем оценку в сообщении
            message.UserRating = isHelpful;
            await _dataService.UpdateChatMessageAsync(message);

            // Если ответ был из базы знаний, обновляем KnowledgeItem
            if (!string.IsNullOrEmpty(message.SourceKnowledgeItemId))
            {
                var knowledgeItem = await _dataService.GetKnowledgeItemAsync(message.SourceKnowledgeItemId);
                if (knowledgeItem != null)
                {
                    await _dataService.UpdateKnowledgeItemRatingAsync(knowledgeItem, isHelpful, feedback);
                }
            }
            else if (!isHelpful)
            {
                // Если негативная оценка на общий ответ, создаем проблемную запись
                await CreateProblematicItemFromMessage(message, feedback);
            }
            return true;
        }

        private async Task CreateProblematicItemFromMessage(ChatMessage message, string reason)
        {
            // Находим вопрос пользователя, на который отвечали
            var sessionMessages = await _dataService.GetChatMessagesBySessionAsync(message.SessionId);
            var userMessage = sessionMessages
                .Where(m => m.IsUserMessage && m.Timestamp < message.Timestamp)
                .OrderByDescending(m => m.Timestamp)
                .FirstOrDefault();

            if (userMessage != null)
            {
                var newItem = new KnowledgeItem
                {
                    Question = userMessage.Text,
                    Answer = message.Text,
                    Intent = "problematic",
                    Confidence = 0.2,
                    NegativeRatings = 1,
                    LastNegativeReason = reason,
                };

                await _dataService.AddKnowledgeItemAsync(newItem);
            }
        }

    }
}

