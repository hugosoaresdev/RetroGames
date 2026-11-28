using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public class JogoServiceTests
{
    private readonly Mock<IJogoRepository> repositorioJogo;
    private readonly Mock<IPlataformaRepository> repositorioPlataforma;
    private readonly Mock<ICondicaoJogoRepository> repositorioCondicaoJogo;
    private readonly Mock<IGeneroRepository> repositorioGenero;
    private readonly Mock<IJogoGeneroRepository> repositorioJogoGenero;
    private readonly Mock<IRepositorySet> repositorio;
    private readonly Mock<IUsuarioAtualService> usuarioAtual;
    private readonly JogoService servico;

    public JogoServiceTests()
    {
        repositorioJogo = new Mock<IJogoRepository>();
        repositorioPlataforma = new Mock<IPlataformaRepository>();
        repositorioCondicaoJogo = new Mock<ICondicaoJogoRepository>();
        repositorioGenero = new Mock<IGeneroRepository>();
        repositorioJogoGenero = new Mock<IJogoGeneroRepository>();
        repositorio = new Mock<IRepositorySet>();
        usuarioAtual = new Mock<IUsuarioAtualService>();

        repositorio
            .SetupGet(r => r.Jogo)
            .Returns(repositorioJogo.Object);

        repositorio
            .SetupGet(r => r.Plataforma)
            .Returns(repositorioPlataforma.Object);

        repositorio
            .SetupGet(r => r.CondicaoJogo)
            .Returns(repositorioCondicaoJogo.Object);

        repositorio
            .SetupGet(r => r.Genero)
            .Returns(repositorioGenero.Object);

        repositorio
            .SetupGet(r => r.JogoGenero)
            .Returns(repositorioJogoGenero.Object);

        usuarioAtual
            .SetupGet(u => u.EhAdministrador)
            .Returns(false);

        servico = new JogoService(repositorio.Object, usuarioAtual.Object);
    }

    private void PrepararReferenciasValidas()
    {
        repositorioPlataforma
            .Setup(r => r.BuscarPorIdAsync(1))
            .ReturnsAsync(new Plataforma { Id = 1, Nome = "Mega Drive" });

        repositorioCondicaoJogo
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<CondicaoJogo>
            {
                new() { Id = 2, Descricao = "Bom estado" }
            });

        repositorioGenero
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<Genero>
            {
                new() { Id = 3, Nome = "Aventura" }
            });
    }

    [Fact]
    public async Task Inserir_PlataformaInexistente_LancaPlataformaNaoEncontradaENaoGrava()
    {
        // Arrange
        var jogo = new Jogo { IdPlataforma = 99, IdCondicaoJogo = 2 };

        repositorioPlataforma
            .Setup(r => r.BuscarPorIdAsync(99))
            .ReturnsAsync((Plataforma?)null);

        // Act
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => servico.InserirAsync(jogo, new List<int> { 3 }));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA, erro.Erro);
        repositorioJogo.Verify(
            r => r.InserirAsync(It.IsAny<Jogo>()),
            Times.Never);
    }

    [Fact]
    public async Task Inserir_CondicaoInexistente_LancaCondicaoNaoEncontradaENaoGrava()
    {
        // Arrange
        var jogo = new Jogo { IdPlataforma = 1, IdCondicaoJogo = 99 };

        repositorioPlataforma
            .Setup(r => r.BuscarPorIdAsync(1))
            .ReturnsAsync(new Plataforma { Id = 1 });

        repositorioCondicaoJogo
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<CondicaoJogo>());

        // Act
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => servico.InserirAsync(jogo, new List<int> { 3 }));

        // Assert
        Assert.Equal(BusinessErrors.CONDICAO_NAO_ENCONTRADA, erro.Erro);
        repositorioJogo.Verify(
            r => r.InserirAsync(It.IsAny<Jogo>()),
            Times.Never);
    }

    [Fact]
    public async Task Inserir_GeneroInexistente_LancaGeneroNaoEncontradoENaoGrava()
    {
        // Arrange
        var jogo = new Jogo { IdPlataforma = 1, IdCondicaoJogo = 2 };
        PrepararReferenciasValidas();

        // Act
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => servico.InserirAsync(jogo, new List<int> { 99 }));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NAO_ENCONTRADO, erro.Erro);
        repositorioJogo.Verify(
            r => r.InserirAsync(It.IsAny<Jogo>()),
            Times.Never);
    }

    [Fact]
    public async Task Listar_ComGeneroEnviaSomenteIdsDosJogosDoGenero()
    {
        // Arrange
        repositorioJogoGenero
            .Setup(r => r.ListarTodosAsync())
            .ReturnsAsync(new List<JogoGenero>
            {
                new() { IdJogo = 10, IdGenero = 4 },
                new() { IdJogo = 20, IdGenero = 5 },
                new() { IdJogo = 30, IdGenero = 4 }
            });

        repositorioJogo
            .Setup(r => r.ListarAsync(
                null, null, It.IsAny<List<int>>(), false, 1, 10))
            .ReturnsAsync((new List<Jogo>(), 0));

        // Act
        await servico.ListarAsync(
            null, null, 4, false, 1, 10);

        // Assert
        repositorioJogo.Verify(r => r.ListarAsync(
            null,
            null,
            It.Is<List<int>?>(ids =>
                ids != null && ids.SequenceEqual(new[] { 10, 30 })),
            false,
            1,
            10), Times.Once);
    }

    [Fact]
    public async Task Listar_SemGeneroNaoConsultaVinculosENaoFiltraIds()
    {
        // Arrange
        repositorioJogo
            .Setup(r => r.ListarAsync(
                null, null, null, false, 1, 10))
            .ReturnsAsync((new List<Jogo>(), 0));

        // Act
        await servico.ListarAsync(
            null, null, null, false, 1, 10);

        // Assert
        repositorioJogoGenero.Verify(
            r => r.ListarTodosAsync(),
            Times.Never);

        repositorioJogo.Verify(r => r.ListarAsync(
            null, null, null, false, 1, 10), Times.Once);
    }

    [Fact]
    public async Task Listar_ComJogosMontaNomeDaPlataformaEDescricaoDaCondicao()
    {
        // Arrange
        var jogo = new Jogo
        {
            Id = 10,
            IdPlataforma = 1,
            IdCondicaoJogo = 2
        };

        repositorioJogo
            .Setup(r => r.ListarAsync(
                null, null, null, false, 1, 10))
            .ReturnsAsync((new List<Jogo> { jogo }, 1));

        repositorioPlataforma
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<Plataforma>
            {
                new() { Id = 1, Nome = "Mega Drive" }
            });

        repositorioCondicaoJogo
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<CondicaoJogo>
            {
                new() { Id = 2, Descricao = "Bom estado" }
            });

        repositorioGenero
            .Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<Genero>());

        repositorioJogoGenero
            .Setup(r => r.ListarPorJogosAsync(
                It.IsAny<List<int>>()))
            .ReturnsAsync(new List<JogoGenero>());

        // Act
        var (jogos, total) = await servico.ListarAsync(
            null, null, null, false, 1, 10);

        // Assert
        Assert.Equal(1, total);
        Assert.Single(jogos);
        Assert.Equal("Mega Drive", jogos[0].NomePlataforma);
        Assert.Equal("Bom estado", jogos[0].DescricaoCondicaoJogo);
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaJogoNaoEncontrado()
    {
        // Arrange
        repositorioJogo
            .Setup(r => r.BuscarPorIdAsync(99))
            .ReturnsAsync((Jogo?)null);

        // Act
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => servico.BuscarPorIdAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_NAO_ENCONTRADO, erro.Erro);
    }

    [Fact]
    public async Task Desativar_IdInexistente_LancaJogoNaoEncontradoENaoDesativa()
    {
        // Arrange
        repositorioJogo
            .Setup(r => r.BuscarPorIdAsync(99))
            .ReturnsAsync((Jogo?)null);

        // Act
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => servico.DesativarAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_NAO_ENCONTRADO, erro.Erro);
        repositorioJogo.Verify(
            r => r.DesativarAsync(99),
            Times.Never);
    }
}