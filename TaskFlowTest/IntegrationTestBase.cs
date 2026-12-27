using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TaskFlow_API.Data;
using TaskFlowTest.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;


namespace TaskFlowTest
{
    public class IntegrationTestBase : IClassFixture<TaskFlowTestFactory>, IDisposable
    {
        protected readonly TaskFlowTestFactory _factory;
        protected readonly HttpClient _client;
        public IntegrationTestBase(TaskFlowTestFactory factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
            // Preparar una base de datos limpia para cada prueba
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<TaskFlowDbContext>();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }

        public void Dispose()
        {
            _client.Dispose();
        }

  protected async Task<HttpClient> CreateAuthenticatedClientAsync(
    bool includeCsrf = true)
{
    // Crear cliente HTTP con soporte para cookies
    var client = _factory.CreateClient(
        new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

    // Crear credenciales únicas
    var email = $"test-{Guid.NewGuid():N}@example.com";
    var password = "TestPassword123!";

    // Registrar usuario
    var registerResponse = await client.PostAsJsonAsync(
        "/register",
        new
        {
            Email = email,
            Password = password
        });

    registerResponse.EnsureSuccessStatusCode();

    // Iniciar sesión utilizando Bearer
    var loginResponse = await client.PostAsJsonAsync(
        "/login?useCookies=false",
        new
        {
            Email = email,
            Password = password
        });

    loginResponse.EnsureSuccessStatusCode();

    // Obtener token de autenticación
    using var json = JsonDocument.Parse(
        await loginResponse.Content.ReadAsStringAsync());

    var token = json.RootElement
        .GetProperty("accessToken")
        .GetString();

    Assert.False(string.IsNullOrEmpty(token));

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    // Configurar protección CSRF
    if (includeCsrf)
    {
        var csrfResponse = await client.GetAsync(
            "/api/csrf-token");

        csrfResponse.EnsureSuccessStatusCode();

        using var csrfJson = JsonDocument.Parse(
            await csrfResponse.Content.ReadAsStringAsync());

        var csrfToken = csrfJson.RootElement
            .GetProperty("token")
            .GetString();

        Assert.False(string.IsNullOrEmpty(csrfToken));

        client.DefaultRequestHeaders.Add(
            "X-CSRF-TOKEN",
            csrfToken);
    }

    return client;
}

    }

}
