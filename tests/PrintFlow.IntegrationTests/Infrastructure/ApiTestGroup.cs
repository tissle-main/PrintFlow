namespace PrintFlow.IntegrationTests.Infrastructure;

[CollectionDefinition(Name)]
public sealed class ApiTestGroup : ICollectionFixture<PrintFlowApiFactory>
{
    #region Static
    public const string Name = "Api";
    #endregion
}