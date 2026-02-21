using CodeCoffe.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeCoffe.Application.Common.Interfaces;

public interface ICodeCoffeDbContext
{
    DbSet<User> Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
