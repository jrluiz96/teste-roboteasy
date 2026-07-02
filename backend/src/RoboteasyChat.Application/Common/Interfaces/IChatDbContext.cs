using RoboteasyChat.Domain.Messages;
using RoboteasyChat.Domain.Users;

namespace RoboteasyChat.Application.Common.Interfaces;

public interface IChatDbContext
{
    DbSet<User> Users { get; }

    DbSet<Message> Messages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
