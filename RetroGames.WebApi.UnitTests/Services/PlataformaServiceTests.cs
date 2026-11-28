using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public class PlataformaServiceTests
{
    private readonly Mock<IPlataformaRepository> repositorioPlataforma;
    private readonly Mock<IRepositorySet> repositorio;
    private readonly PlataformaService servico;

    public PlataformaServiceTests()
    {
        repositorioPlataforma = new Mock<IPlataformaRepository>();
        repositorio = new Mock<IRepositorySet>();

        repositorio
            .SetupGet(r => r.Plataforma)
            .Returns(repositorioPlataforma.Object);

        servico = new PlataformaService(repositorio.Object);
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaNaoEncontrada()
    {
        // Arrange
        repositorioPlataforma
            .Setup(r => r.BuscarPorIdAsync(999))
            .ReturnsAsync((Plataforma?)null);

        // Act
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(
            () => servico.BuscarPorIdAsync(999));

        // Assert
        Assert.Equal(
            BusinessErrors.PLATAFORMA_NAO_ENCONTRADA,
            erro.Erro);
    }

    [Fact]
public async Task Inserir_NomeJaCadastrado_LancaNomeDuplicadoENaoInsere()
{
    // Arrange
    var plataforma = new Plataforma { Nome = "Mega Drive" };

    repositorioPlataforma
        .Setup(r => r.ExisteComNomeAsync("Mega Drive", null))
        .ReturnsAsync(true);

    // Act
    var erro = await Assert.ThrowsAsync<BusinessRuleException>(
        () => servico.InserirAsync(plataforma));

    // Assert
    Assert.Equal(BusinessErrors.PLATAFORMA_NOME_DUPLICADO, erro.Erro);
    repositorioPlataforma.Verify(
        r => r.InserirAsync(It.IsAny<Plataforma>()),
        Times.Never);
}

[Fact]
public async Task Inserir_RepositorioIndicaDuplicidade_LancaNomeDuplicado()
{
    // Arrange
    var plataforma = new Plataforma { Nome = "Mega Drive" };

    repositorioPlataforma
        .Setup(r => r.ExisteComNomeAsync("Mega Drive", null))
        .ReturnsAsync(false);

    repositorioPlataforma
        .Setup(r => r.InserirAsync(plataforma))
        .ThrowsAsync(new RegistroDuplicadoException());

    // Act
    var erro = await Assert.ThrowsAsync<BusinessRuleException>(
        () => servico.InserirAsync(plataforma));

    // Assert
    Assert.Equal(BusinessErrors.PLATAFORMA_NOME_DUPLICADO, erro.Erro);
}

[Fact]
public async Task Inserir_NomeLivre_DevolvePlataformaComIdGerado()
{
    // Arrange
    var plataforma = new Plataforma { Nome = "Mega Drive" };

    repositorioPlataforma
        .Setup(r => r.ExisteComNomeAsync("Mega Drive", null))
        .ReturnsAsync(false);

    repositorioPlataforma
        .Setup(r => r.InserirAsync(plataforma))
        .ReturnsAsync(42);

    // Act
    var resultado = await servico.InserirAsync(plataforma);

    // Assert
    Assert.Equal(42, resultado.Id);
    Assert.Same(plataforma, resultado);
}

[Fact]
public async Task Alterar_MantemProprioNome_GravaAlteracao()
{
    // Arrange
    var plataforma = new Plataforma
    {
        Id = 12,
        Nome = "Mega Drive"
    };

    repositorioPlataforma
        .Setup(r => r.BuscarPorIdAsync(12))
        .ReturnsAsync(plataforma);

    repositorioPlataforma
        .Setup(r => r.ExisteComNomeAsync("Mega Drive", 12))
        .ReturnsAsync(false);

    repositorioPlataforma
        .Setup(r => r.AlterarAsync(plataforma))
        .Returns(Task.CompletedTask);

    // Act
    await servico.AlterarAsync(plataforma);

    // Assert
    repositorioPlataforma.Verify(
        r => r.AlterarAsync(plataforma),
        Times.Once);
}

[Fact]
public async Task Excluir_PlataformaComJogos_LancaPossuiJogosENaoExclui()
{
    // Arrange
    var plataforma = new Plataforma
    {
        Id = 12,
        Nome = "Mega Drive"
    };

    repositorioPlataforma
        .Setup(r => r.BuscarPorIdAsync(12))
        .ReturnsAsync(plataforma);

    repositorioPlataforma
        .Setup(r => r.PossuiJogosAsync(12))
        .ReturnsAsync(true);

    // Act
    var erro = await Assert.ThrowsAsync<BusinessRuleException>(
        () => servico.ExcluirAsync(12));

    // Assert
    Assert.Equal(BusinessErrors.PLATAFORMA_POSSUI_JOGOS, erro.Erro);
    repositorioPlataforma.Verify(
        r => r.ExcluirAsync(12),
        Times.Never);
}
}