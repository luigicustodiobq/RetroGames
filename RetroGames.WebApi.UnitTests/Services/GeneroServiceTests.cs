using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;
using RetroGames.Services.Erros;

namespace RetroGames.WebApi.UnitTests.Services;

/// <summary>Gêneros: listagem e manutenção pelo administrador (C08, erros 105, 107 e 108).</summary>
public class GeneroServiceTests
{
    private readonly Mock<IGeneroRepository> generoRepository = new();
    private readonly Mock<IRepositorySet> repositorio = new();
    private readonly GeneroService service;

    public GeneroServiceTests()
    {
        repositorio.Setup(r => r.Genero).Returns(generoRepository.Object);
        service = new GeneroService(repositorio.Object);
    }

    [Fact]
    public async Task Listar_DevolveOsGenerosDoRepository()
    {
        // Arrange
        var generos = new List<Genero>
        {
            new() { Id = 1, Nome = "Ação" },
            new() { Id = 2, Nome = "RPG" }
        };
        generoRepository.Setup(r => r.ListarAsync()).ReturnsAsync(generos);

        // Act
        var resultado = await service.ListarAsync();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Equal(new[] { "Ação", "RPG" }, resultado.Select(g => g.Nome));
        generoRepository.Verify(r => r.ListarAsync(), Times.Once);
    }

    [Fact]
    public async Task Listar_SemGeneros_DevolveListaVazia()
    {
        // Arrange
        generoRepository.Setup(r => r.ListarAsync()).ReturnsAsync(new List<Genero>());

        // Act
        var resultado = await service.ListarAsync();

        // Assert
        Assert.Empty(resultado);
    }

    // ---------------------------------------------------------------
    // C08: manutenção de gêneros (mesmo comportamento das plataformas)
    // ---------------------------------------------------------------

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaGeneroNaoEncontrado()
    {
        // Arrange
        generoRepository.Setup(r => r.BuscarPorIdAsync(99)).ReturnsAsync((Genero?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.BuscarPorIdAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NAO_ENCONTRADO, excecao.Erro);
    }

    [Fact]
    public async Task Inserir_NomeJaCadastrado_LancaNomeDuplicadoENaoGrava()
    {
        // Arrange
        generoRepository.Setup(r => r.ExisteComNomeAsync("RPG", null)).ReturnsAsync(true);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.InserirAsync(new Genero { Nome = "RPG" }));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NOME_DUPLICADO, excecao.Erro);
        Assert.Equal(107, excecao.Erro.Code);
        generoRepository.Verify(r => r.InserirAsync(It.IsAny<Genero>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_RepositoryLancaRegistroDuplicado_LancaNomeDuplicado()
    {
        // Arrange: outra requisição gravou o mesmo nome entre a verificação e o INSERT.
        generoRepository.Setup(r => r.ExisteComNomeAsync("RPG", null)).ReturnsAsync(false);
        generoRepository
            .Setup(r => r.InserirAsync(It.IsAny<Genero>()))
            .ThrowsAsync(new RegistroDuplicadoException("Duplicado", new Exception()));

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.InserirAsync(new Genero { Nome = "RPG" }));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NOME_DUPLICADO, excecao.Erro);
    }

    [Fact]
    public async Task Inserir_NomeLivre_DevolveGeneroComIdGeradoENomeSemEspacos()
    {
        // Arrange
        generoRepository.Setup(r => r.ExisteComNomeAsync("Puzzle", null)).ReturnsAsync(false);
        generoRepository.Setup(r => r.InserirAsync(It.IsAny<Genero>())).ReturnsAsync(12);

        // Act
        var criado = await service.InserirAsync(new Genero { Nome = "  Puzzle  " });

        // Assert
        Assert.Equal(12, criado.Id);
        Assert.Equal("Puzzle", criado.Nome);
        generoRepository.Verify(r => r.InserirAsync(It.Is<Genero>(g => g.Nome == "Puzzle")), Times.Once);
    }

    [Fact]
    public async Task Alterar_IdInexistente_LancaGeneroNaoEncontradoENaoAltera()
    {
        // Arrange
        generoRepository.Setup(r => r.BuscarPorIdAsync(99)).ReturnsAsync((Genero?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.AlterarAsync(new Genero { Id = 99, Nome = "Corrida" }));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NAO_ENCONTRADO, excecao.Erro);
        generoRepository.Verify(r => r.AlterarAsync(It.IsAny<Genero>()), Times.Never);
    }

    [Fact]
    public async Task Alterar_NomeDeOutroGenero_LancaNomeDuplicadoENaoAltera()
    {
        // Arrange
        generoRepository.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Genero { Id = 1, Nome = "Ação" });
        generoRepository.Setup(r => r.ExisteComNomeAsync("RPG", 1)).ReturnsAsync(true);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.AlterarAsync(new Genero { Id = 1, Nome = "RPG" }));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NOME_DUPLICADO, excecao.Erro);
        generoRepository.Verify(r => r.AlterarAsync(It.IsAny<Genero>()), Times.Never);
    }

    [Fact]
    public async Task Alterar_MantendoOProprioNome_AceitaEChamaAlterar()
    {
        // Arrange: a verificação ignora o próprio Id, então manter o nome não é duplicidade.
        generoRepository.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Genero { Id = 1, Nome = "Ação" });
        generoRepository.Setup(r => r.ExisteComNomeAsync("Ação", 1)).ReturnsAsync(false);

        // Act
        var alterado = await service.AlterarAsync(new Genero { Id = 1, Nome = "Ação" });

        // Assert
        Assert.Equal("Ação", alterado.Nome);
        generoRepository.Verify(r => r.AlterarAsync(It.Is<Genero>(g => g.Id == 1 && g.Nome == "Ação")), Times.Once);
    }

    [Fact]
    public async Task Excluir_GeneroComJogos_LancaPossuiJogosENaoExclui()
    {
        // Arrange
        generoRepository.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Genero { Id = 1, Nome = "Ação" });
        generoRepository.Setup(r => r.PossuiJogosAsync(1)).ReturnsAsync(true);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.ExcluirAsync(1));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_POSSUI_JOGOS, excecao.Erro);
        Assert.Equal(108, excecao.Erro.Code);
        generoRepository.Verify(r => r.ExcluirAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Excluir_GeneroSemJogos_ChamaExcluir()
    {
        // Arrange
        generoRepository.Setup(r => r.BuscarPorIdAsync(5)).ReturnsAsync(new Genero { Id = 5, Nome = "Puzzle" });
        generoRepository.Setup(r => r.PossuiJogosAsync(5)).ReturnsAsync(false);

        // Act
        await service.ExcluirAsync(5);

        // Assert
        generoRepository.Verify(r => r.ExcluirAsync(5), Times.Once);
    }

    [Fact]
    public async Task Excluir_IdInexistente_LancaGeneroNaoEncontradoENaoExclui()
    {
        // Arrange
        generoRepository.Setup(r => r.BuscarPorIdAsync(99)).ReturnsAsync((Genero?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.ExcluirAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NAO_ENCONTRADO, excecao.Erro);
        generoRepository.Verify(r => r.ExcluirAsync(It.IsAny<int>()), Times.Never);
    }
}
