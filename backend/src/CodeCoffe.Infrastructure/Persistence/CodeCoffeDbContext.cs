using CodeCoffe.Application.Common.Interfaces;
using CodeCoffe.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeCoffe.Infrastructure.Persistence;

public class CodeCoffeDbContext : DbContext, ICodeCoffeDbContext
{
    public CodeCoffeDbContext(DbContextOptions<CodeCoffeDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.StreamKey).IsRequired().HasMaxLength(50);
        });
    }
}
