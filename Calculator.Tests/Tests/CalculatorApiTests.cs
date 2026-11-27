using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Calculator.Api.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;

namespace Calculator.Tests.Tests;

[TestFixture]
public sealed class CalculatorApiTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [TestCase(2, 3, 5)]
    [TestCase(-5, 8, 3)]
    [TestCase(0, 0, 0)]
    public async Task Add_ReturnsExpectedResult(double first, double second, double expected)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/calculator/calculate",
            new CalculationRequest
            {
                Operation = "add",
                FirstNumber = first,
                SecondNumber = second
            });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var body = await response.Content.ReadFromJsonAsync<CalculationResponse>();
        Assert.That(body, Is.Not.Null);
        Assert.That(body!.Result, Is.EqualTo(expected).Within(0.000001));
    }

    [Test]
    public async Task Multiply_ReturnsExpectedResult()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/calculator/calculate",
            new CalculationRequest
            {
                Operation = "multiply",
                FirstNumber = 6,
                SecondNumber = 7
            });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var body = await response.Content.ReadFromJsonAsync<CalculationResponse>();
        Assert.That(body, Is.Not.Null);
        Assert.That(body!.Result, Is.EqualTo(42));
    }

    [Test]
    public async Task DivideByZero_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/calculator/calculate",
            new CalculationRequest
            {
                Operation = "divide",
                FirstNumber = 10,
                SecondNumber = 0
            });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);

        Assert.That(
            json.RootElement.GetProperty("error").GetString(),
            Does.Contain("Division by zero"));
    }
}
