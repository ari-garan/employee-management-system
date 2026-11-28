using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Infrastructure.Data;

namespace EmployeeManagement.Tests;

public sealed class WeekThreeApiIntegrationTests
{
    private const string EngineeringDepartmentId = "b661be5d-84ef-4af1-97e2-beb295c7377c";

    [Fact]
    public async Task AdminPolicy_ReturnsUnauthorizedForbiddenAndSuccessForTheSameRoute()
    {
        await using var host = new EmployeeApiTestHost();
        using var unauthenticated = await host.Client.GetAsync("/api/employees/management-summary");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);

        var employeeToken = await host.CreateTokenAsync("Employee");
        using var employeeRequest = Authorized(HttpMethod.Get, "/api/employees/management-summary", employeeToken);
        using var forbidden = await host.Client.SendAsync(employeeRequest);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);

        var adminToken = await host.CreateTokenAsync("Admin");
        using var adminRequest = Authorized(HttpMethod.Get, "/api/employees/management-summary", adminToken);
        using var allowed = await host.Client.SendAsync(adminRequest);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
    }

    [Fact]
    public async Task EmployeeApi_ValidatesCreatesFindsUpdatesAndDeletesEmployees()
    {
        await using var host = new EmployeeApiTestHost();
        var token = await host.CreateTokenAsync("Admin");

        using var invalidRequest = Authorized(HttpMethod.Post, "/api/employees", token,
            new { firstName = "", lastName = "Bad", email = "invalid", departmentId = Guid.Empty,
                baseSalary = -1, currency = "USD", role = "Staff" });
        using var invalid = await host.Client.SendAsync(invalidRequest);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal("application/problem+json", invalid.Content.Headers.ContentType?.MediaType);

        using var createRequest = Authorized(HttpMethod.Post, "/api/employees", token, EmployeePayload("WeekThree", "Alpha", "weekthree.alpha@example.com"));
        using var created = await host.Client.SendAsync(createRequest);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        using var createdBody = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var employeeId = createdBody.RootElement.GetProperty("id").GetGuid();

        using var get = await host.Client.GetAsync($"/api/employees/{employeeId}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        using var duplicateRequest = Authorized(HttpMethod.Post, "/api/employees", token,
            EmployeePayload("WeekThree", "Alpha", "WEEKTHREE.ALPHA@example.com"));
        using var duplicate = await host.Client.SendAsync(duplicateRequest);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal("application/problem+json", duplicate.Content.Headers.ContentType?.MediaType);

        using var updateRequest = Authorized(HttpMethod.Put, $"/api/employees/{employeeId}", token,
            EmployeePayload("WeekThree", "Alpha", "weekthree.alpha@example.com", 91_000m));
        using var updated = await host.Client.SendAsync(updateRequest);
        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);

        using var deleteRequest = Authorized(HttpMethod.Delete, $"/api/employees/{employeeId}", token);
        using var deleted = await host.Client.SendAsync(deleteRequest);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    [Fact]
    public async Task EmployeeApi_PaginatesEqualNamesInStableIdOrder()
    {
        await using var host = new EmployeeApiTestHost();
        var token = await host.CreateTokenAsync("Admin");
        var testGroup = $"Tied{Guid.NewGuid():N}";
        var ids = new List<string>();
        foreach (var number in Enumerable.Range(1, 8))
        {
            using var createRequest = Authorized(HttpMethod.Post, "/api/employees", token,
                EmployeePayload(testGroup, "Name", $"tie-{number}-{testGroup}@example.com"));
            using var created = await host.Client.SendAsync(createRequest);
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            using var body = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
            ids.Add(body.RootElement.GetProperty("id").GetString()!);
        }

        var actual = new List<string>();
        for (var page = 1; page <= 8; page++)
        {
            using var response = await host.Client.GetAsync(
                $"/api/employees?search={testGroup}&page={page}&pageSize=1");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.Equal(8, body.RootElement.GetProperty("totalCount").GetInt32());
            actual.Add(body.RootElement.GetProperty("items")[0].GetProperty("id").GetString()!);
        }

        Assert.Equal(ids.OrderBy(id => id, StringComparer.Ordinal), actual);
    }

    [Fact]
    public async Task MissingEmployee_ReturnsNotFoundProblemDetails_AndHealthReportsDatabaseReady()
    {
        await using var host = new EmployeeApiTestHost();
        using var missing = await host.Client.GetAsync($"/api/employees/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("application/problem+json", missing.Content.Headers.ContentType?.MediaType);

        using var health = await host.Client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        using var body = JsonDocument.Parse(await health.Content.ReadAsStringAsync());
        Assert.Equal("Healthy", body.RootElement.GetProperty("status").GetString());
    }

    private static object EmployeePayload(string first, string last, string email, decimal salary = 80_000m) => new
    {
        firstName = first,
        lastName = last,
        email,
        departmentId = EngineeringDepartmentId,
        baseSalary = salary,
        currency = "USD",
        role = "Staff"
    };

    private static HttpRequestMessage Authorized(HttpMethod method, string path, string token, object? body = null)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null) request.Content = JsonContent.Create(body);
        return request;
    }

    private sealed class EmployeeApiTestHost : IAsyncDisposable
    {
        private readonly SqliteConnection _databaseAnchor;
        private readonly WebApplicationFactory<Program> _factory;

        public HttpClient Client { get; }

        public EmployeeApiTestHost()
        {
            var connectionString = $"Data Source=week3-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
            _databaseAnchor = new SqliteConnection(connectionString);
            _databaseAnchor.Open();

            _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:EmployeeDatabase"] = connectionString,
                        ["Jwt:SigningKey"] = "WeekThreeIntegrationTestSigningKey0123456789",
                        ["Logging:LogLevel:Default"] = "Warning",
                        ["Logging:LogLevel:Microsoft.EntityFrameworkCore"] = "Warning"
                    }));
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<DbContextOptions<EmployeeManagementDbContext>>();
                    services.AddDbContext<EmployeeManagementDbContext>(options => options.UseSqlite(connectionString));
                });
            });
            Client = _factory.CreateClient();
        }

        public async Task<string> CreateTokenAsync(string role)
        {
            using var response = await Client.PostAsJsonAsync("/api/auth/dev-token", new { role });
            response.EnsureSuccessStatusCode();
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return body.RootElement.GetProperty("accessToken").GetString()!;
        }

        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            await _factory.DisposeAsync();
            await _databaseAnchor.DisposeAsync();
        }
    }
}
