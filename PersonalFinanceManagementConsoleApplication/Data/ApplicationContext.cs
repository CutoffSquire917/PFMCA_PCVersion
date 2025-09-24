using Microsoft.EntityFrameworkCore;
using PersonalFinanceManagementConsoleApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Category> Categories { get; set; }

        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Account>(builder =>
            {
                builder.HasMany(e => e.Transactions).WithOne(e => e.Account).HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
                builder.HasIndex(e => e.CardNumber).IsUnique();
            });

            modelBuilder.Entity<User>(builder =>
            {
                builder.HasKey(a => a.Id);
                builder.Property(e => e.AccountId).IsRequired(false);
                builder.HasIndex(e => e.Email).IsUnique();
                builder.HasOne(e => e.Account).WithOne(e => e.User).HasForeignKey<User>(e => e.AccountId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Transaction>(builder =>
            {
                builder.HasOne(e => e.Account).WithMany(e => e.Transactions).OnDelete(DeleteBehavior.SetNull);
                builder.HasOne(e => e.Category).WithMany(e => e.Transactions).OnDelete(DeleteBehavior.SetNull);
                builder.Property(e => e.AccountId).IsRequired(false);
                builder.Property(e => e.CategoryId).IsRequired(false);
            });

            modelBuilder.Entity<Category>(builder =>
            {
                builder.HasMany(e => e.Transactions).WithOne(e => e.Category).OnDelete(DeleteBehavior.SetNull);
            });

        }

    }
}
