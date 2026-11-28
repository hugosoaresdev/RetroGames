using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public class CondicaoJogoServiceTests
{
    [Fact]
    public async Task Listar_DevolveCondicoesRetornadasPeloRepositorio()
    {
        // Arrange
        var condicoesEsperadas = new List<CondicaoJogo>
        {
            new() { Id = 1, Descricao = "Bom estado" },
            new() { Id = 2, Descricao = "Regular" }
        };

        var repositorioCondicaoJogo = new Mock<ICondicaoJogoRepository>();
        repositorioCondicaoJogo
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(condicoesEsperadas);

        var repositorio = new Mock<IRepositorySet>();
        repositorio
            .SetupGet(r => r.CondicaoJogo)
            .Returns(repositorioCondicaoJogo.Object);

        var servico = new CondicaoJogoService(repositorio.Object);

        // Act
        var resultado = await servico.ListarAsync();

        // Assert
        Assert.Equal(condicoesEsperadas, resultado);
    }
}