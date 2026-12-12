using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ExpenseSplit> ExpenseSplits => Set<ExpenseSplit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Chaves primárias compostas (as tabelas de junção não têm Id)
        modelBuilder.Entity<GroupMember>()
            .HasKey(gm => new { gm.GroupId, gm.UserId });

        modelBuilder.Entity<ExpenseSplit>()
            .HasKey(es => new { es.ExpenseId, es.UserId });

        // O email de cada utilizador tem de ser único
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Precisão do dinheiro: 12 dígitos no total, 2 casas decimais
        modelBuilder.Entity<Expense>()
            .Property(e => e.Amount)
            .HasPrecision(12, 2);

        modelBuilder.Entity<ExpenseSplit>()
            .Property(es => es.AmountOwed)
            .HasPrecision(12, 2);
    }
}