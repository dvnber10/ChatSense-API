using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatSense.Infrastructure.Persistence
{
    public class ChatSenseDbContext : DbContext
    {
        public ChatSenseDbContext(DbContextOptions<ChatSenseDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserModel> Users => Set<UserModel>();
        public DbSet<CompanyModel> Companies => Set<CompanyModel>();
        public DbSet<ProductModel> Products => Set<ProductModel>();
        public DbSet<CartModel> Carts => Set<CartModel>();
        public DbSet<CartItemModel> CartItems => Set<CartItemModel>();
        public DbSet<OrderModel> Orders => Set<OrderModel>();
        public DbSet<ConversationModel> Conversations => Set<ConversationModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ChatSenseDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}