using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json; // <— add
using IncluVisionAPI;
using IncluVisionAPI.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class DenunciasControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly HttpClient _client;

	public DenunciasControllerTests(WebApplicationFactory<Program> factory)
	{
		_client = factory.CreateClient();
	}

	private async Task<string> GetTokenAsync()
	{
		var login = new { username = "admin", password = "123" };
		var resp = await _client.PostAsJsonAsync("/Auth/login", login);
		resp.EnsureSuccessStatusCode();

		var doc = await resp.Content.ReadFromJsonAsync<JsonDocument>();
		Assert.NotNull(doc);
		Assert.True(doc!.RootElement.TryGetProperty("token", out var tokenProp), "Resposta de login não contém 'token'.");

		var token = tokenProp.GetString();
		Assert.False(string.IsNullOrWhiteSpace(token), "Token vazio.");
		return token!;
	}

	[Fact]
	public async Task GetAll_Returns401_WithoutToken()
	{
		var resp = await _client.GetAsync("/Denuncias");
		Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
	}

	[Fact]
	public async Task GetAll_Returns200_WithValidToken()
	{
		var token = await GetTokenAsync();
		_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

		var resp = await _client.GetAsync("/Denuncias");
		Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
	}

	[Fact]
	public async Task Create_Returns201_WithValidToken()
	{
		var token = await GetTokenAsync();
		_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

		var dto = new DenunciaDTO
		{
			Relato = "Teste de denúncia",
			DataOcorrencia = DateTime.UtcNow,
			Departamento = "RH"
		};

		var resp = await _client.PostAsJsonAsync("/Denuncias", dto);
		Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
	}
}
