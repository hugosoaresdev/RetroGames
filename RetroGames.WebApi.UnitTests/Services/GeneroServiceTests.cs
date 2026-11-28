using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public class GeneroServiceTests
{
    [Fact]
    public async Task Listar_DevolveGenerosRetornadosPeloRepositorio()
    {
        // Arrange
        var generosEsperados = new List<Genero>
        {
            new() { Id = 1, Nome = "Ação" },
            new() { Id = 2, Nome = "Aventura" }
        };

        var repositorioGenero = new Mock<IGeneroRepository>();
        repositorioGenero
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(generosEsperados);

        var repositorio = new Mock<IRepositorySet>();
        repositorio
            .SetupGet(r => r.Genero)
            .Returns(repositorioGenero.Object);

        var servico = new GeneroService(repositorio.Object);

        // Act
        var resultado = await servico.ListarAsync();

        // Assert
        Assert.Equal(generosEsperados, resultado);
    }
}