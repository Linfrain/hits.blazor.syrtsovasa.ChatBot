using hits.blazor.syrtsovasa.ChatBot.Data.Interfaces;
using hits.blazor.syrtsovasa.ChatBot.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace hits.blazor.syrtsovasa.ChatBot.Data.Services
{
    public class DataService(ApplicationDbContext context) : IDataService
    {
        #region KnowledgeItem
        public async Task<KnowledgeItem?> GetKnowledgeItemAsync(string id)
        {
            return await context.KnowledgeItems.FindAsync(id);
        }

        public async Task<List<KnowledgeItem>> GetAllKnowledgeItemsAsync()
        {
            return await context.KnowledgeItems.ToListAsync();
        }

        public async Task<KnowledgeItem> AddKnowledgeItemAsync(KnowledgeItem item)
        {
            context.KnowledgeItems.Add(item);
            await context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> UpdateKnowledgeItemAsync(KnowledgeItem item)
        {
            context.KnowledgeItems.Update(item);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateKnowledgeItemRatingAsync(KnowledgeItem knowledgeItem, bool isHelpful, string feedback)
        {
            if (isHelpful)
            {
                knowledgeItem.PositiveRatings++;
                knowledgeItem.Confidence = Math.Min(knowledgeItem.Confidence + 0.1, 1.0);
            }
            else
            {
                knowledgeItem.NegativeRatings++;
                knowledgeItem.Confidence = Math.Max(knowledgeItem.Confidence - 0.2, 0.1);
                if (!string.IsNullOrEmpty(feedback))
                {
                    knowledgeItem.LastNegativeReason = feedback;
                }
            }
            knowledgeItem.UsageCount++;
            await UpdateKnowledgeItemAsync(knowledgeItem);
            return true;
        }

        public async Task MarkUsed(KnowledgeItem knowledgeItem)
        {
            knowledgeItem.LastUsed = DateTime.Now;
            knowledgeItem.UsageCount++;
            await UpdateKnowledgeItemAsync(knowledgeItem);
        }

        public async Task<bool> DeleteKnowledgeItemAsync(string id)
        {
            var item = await GetKnowledgeItemAsync(id);
            if (item is null) return false;

            context.KnowledgeItems.Remove(item);
            await context.SaveChangesAsync();
            return true;

        }

        public async Task<List<KnowledgeItem>> GetKnowledgeItemsNeedingReviewAsync()
        {
            var allItems = await GetAllKnowledgeItemsAsync();
            return allItems.Where(item => item.NeedsReview || item.Intent == "problematic")
                           .OrderBy(item => item.Confidence)
                           .ToList();
        }
        #endregion

        #region ChatSession
        public async Task<ChatSession?> GetChatSessionAsync(string id)
        {
            try
            {
                return await context.ChatSessions.FindAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex + "Ошибка при загрузке сессии по id");
            }
        }

        public async Task<ChatSession?> GetChatSessionByUserIdAsync(string userId)
        {
            try
            {
                return await context.ChatSessions
                    .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive);
            }
            catch (Exception ex)
            {
                throw new Exception(ex + " Ошибка при получении сессии пользователя " + userId);
            }
        }
        public async Task<ChatSession> CreateChatSessionAsync(string userId)
        {
            try
            {
                var session = new ChatSession
                {
                    UserId = userId,
                    StartTime = DateTime.Now
                };
                context.ChatSessions.Add(session);
                await context.SaveChangesAsync();
                return session;
            }
            catch (Exception ex)
            {
                throw new Exception(ex + " Ошибка при создании сессии для пользователя {UserId} " + userId);
            }
        }
        public async Task<bool> UpdateChatSessionAsync(ChatSession session)
        {
            try
            {
                context.ChatSessions.Update(session);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex + " Ошибка при обновлении сессии");
            }
        }
        public async Task<bool> DeleteChatSessionAsync(string id)
        {
            try
            {
                var session = await GetChatSessionAsync(id);
                if (session == null) return false;

                context.ChatSessions.Remove(session);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex + " Ошибка при удалении сессии");
            }
        }
        #endregion

        #region ChatMessage
        public async Task<ChatMessage?> GetChatMessageAsync(string id)
        {
            try
            {
                return await context.ChatMessages.FindAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex + " Ошибка при получении Chat Message");
            }
        }

        public async Task<List<ChatMessage>> GetChatMessagesBySessionAsync(string sessionId)
        {
            try
            {
                return await context.ChatMessages
                .Where(message => message.SessionId == sessionId)
                .OrderBy(message => message.Timestamp)
                .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex + " Ошибка при получении Chat Messages по id сессии");
            }
        }

        public async Task<ChatMessage> AddChatMessageAsync(ChatMessage message)
        {
            try
            {
                context.ChatMessages.Add(message);
                await context.SaveChangesAsync();
                return message;
            }
            catch (Exception ex)
            {
                throw new Exception(ex + " Ошибка при добавлении Chat Message");
            }
        }

        public async Task<bool> UpdateChatMessageAsync(ChatMessage message)
        {
            try
            {
                context.ChatMessages.Update(message);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex + " Ошибка при обновлении Chat Message");
            }
        }
        public async Task<bool> DeleteChatMessageAsync(string id)
        {
            try
            {
                var message = await GetChatMessageAsync(id);
            if (message is null) return false;

            context.ChatMessages.Remove(message);
            await context.SaveChangesAsync();
            return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex + " Ошибка при удалении Chat Message");
            }
        }
        #endregion
    }
}
