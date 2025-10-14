using System.Net;
using System.Net.Http.Json;
using IncluVisionAPI;
using IncluVisionAPI.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class CandidatosControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CandidatosControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_Returns200()
    {
        var response = await _client.GetAsync("/Candidatos");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_Returns201()
    {
        var dto = new CandidatoDTO
        {
            Nome = "Teste",
            Genero = "Feminino",
            Etnia = "Parda",
            Deficiencia = "Nenhuma",
            Vaga = "Desenvolvedora"
        };

        var response = await _client.PostAsJsonAsync("/Candidatos", dto);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
