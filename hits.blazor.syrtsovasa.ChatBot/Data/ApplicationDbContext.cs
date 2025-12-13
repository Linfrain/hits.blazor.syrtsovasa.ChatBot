using hits.blazor.syrtsovasa.ChatBot.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace hits.blazor.syrtsovasa.ChatBot.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<KnowledgeItem> KnowledgeItems { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<ChatSession> ChatSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<KnowledgeItem>();
            builder.Entity<ChatMessage>();
            builder.Entity<ChatSession>();
        }
    }
}
