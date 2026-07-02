namespace RoboteasyChat.Application.IntegrationTests;

[CollectionDefinition(nameof(ApiTestCollection))]
public sealed class ApiTestCollection : ICollectionFixture<RoboteasyChatApiFactory>;
