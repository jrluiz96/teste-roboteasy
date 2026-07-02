namespace RoboteasyChat.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        ChatDbContext context,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken = default)
    {
        if (await context.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var seedUsers = new[]
        {
            User.Create("Administrador", "admin", passwordHasher.Hash("1234")),
            User.Create("Maria Silva", "maria", passwordHasher.Hash("1234")),
            User.Create("Joao Souza", "joao", passwordHasher.Hash("1234")),
        };

        context.Users.AddRange(seedUsers);
        await context.SaveChangesAsync(cancellationToken);
    }
}
