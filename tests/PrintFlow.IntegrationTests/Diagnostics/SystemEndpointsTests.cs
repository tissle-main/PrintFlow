using System.Net;
using System.Net.Http.Json;
using PrintFlow.Application.Diagnostics;
using PrintFlow.IntegrationTests.Infrastructure;

namespace PrintFlow.IntegrationTests.Diagnostics;

[Collection(ApiTestGroup.Name)]
public sealed class SystemEndpointsTests(PrintFlowApiFactory factory)
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task HealthIsHealthy_WhenDatabaseIsReachable()
    {
        //Act
        HttpResponseMessage response = await this.client.GetAsync(new Uri("/health", UriKind.Relative), TestContext.Current.CancellationToken);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.Should().Be("Healthy");
    }

    [Fact]
    public async Task LivenessResponds()
    {
        //Act
        HttpResponseMessage response = await this.client.GetAsync(new Uri("/health/live", UriKind.Relative), TestContext.Current.CancellationToken);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SystemInfoReportsConnectedDatabase()
    {
        //Act
        SystemInfoResponse? info = await this.client.GetFromJsonAsync<SystemInfoResponse>(
            requestUri: new Uri("/api/system/info", UriKind.Relative),
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        info.Should().NotBeNull();
        info!.Application.Should().Be("PrintFlow");
        info.Environment.Should().Be("Testing");
        info.Database.CanConnect.Should().BeTrue();
        info.Database.ServerVersion.Should().StartWith("18");
        info.Database.PendingMigrations.Should().Be(0);
    }

    [Fact]
    public async Task ApiDocumentationIsDisabled_OutsideDevelopment()
    {
        //Act
        HttpResponseMessage response = await this.client.GetAsync(
            requestUri: new Uri("/openapi/v1.json", UriKind.Relative),
            cancellationToken: TestContext.Current.CancellationToken
        );

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}