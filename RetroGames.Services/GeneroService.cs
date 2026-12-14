using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services.Erros;

namespace RetroGames.Services;

/// <summary>
/// Regras de negócio de gêneros, com o mesmo comportamento das plataformas (C08):
/// nome único (107) e exclusão bloqueada quando há jogos com o gênero (108).
/// </summary>
public class GeneroService : IGeneroService
{
    private readonly IRepositorySet repositorio;

    public GeneroService(IRepositorySet repositorio)
    {
        this.repositorio = repositorio;
    }

    public Task<List<Genero>> ListarAsync()
    {
        return repositorio.Genero.ListarAsync();
    }

    public async Task<Genero> BuscarPorIdAsync(int id)
    {
        return await repositorio.Genero.BuscarPorIdAsync(id)
            ?? throw new BusinessRuleException(BusinessErrors.GENERO_NAO_ENCONTRADO);
    }

    public async Task<Genero> InserirAsync(Genero genero)
    {
        genero.Nome = genero.Nome.Trim();

        if (await repositorio.Genero.ExisteComNomeAsync(genero.Nome))
        {
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO);
        }

        try
        {
            genero.Id = await repositorio.Genero.InserirAsync(genero);
        }
        catch (RegistroDuplicadoException ex)
        {
            // Outra requisição gravou o mesmo nome entre a verificação e o INSERT.
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO, ex);
        }

        return genero;
    }

    public async Task<Genero> AlterarAsync(Genero genero)
    {
        await BuscarPorIdAsync(genero.Id); // erro 105 se não existir

        genero.Nome = genero.Nome.Trim();

        // Ignora o próprio Id: manter o mesmo nome não é duplicidade.
        if (await repositorio.Genero.ExisteComNomeAsync(genero.Nome, genero.Id))
        {
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO);
        }

        try
        {
            await repositorio.Genero.AlterarAsync(genero);
        }
        catch (RegistroDuplicadoException ex)
        {
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO, ex);
        }

        return genero;
    }

    public async Task ExcluirAsync(int id)
    {
        await BuscarPorIdAsync(id); // erro 105 se não existir

        if (await repositorio.Genero.PossuiJogosAsync(id))
        {
            throw new BusinessRuleException(BusinessErrors.GENERO_POSSUI_JOGOS);
        }

        await repositorio.Genero.ExcluirAsync(id);
    }
}
