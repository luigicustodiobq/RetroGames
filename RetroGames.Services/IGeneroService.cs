using RetroGames.Model.Model;

namespace RetroGames.Services;

/// <summary>Regras de negócio de gêneros (C08: manutenção pelo administrador).</summary>
public interface IGeneroService
{
    Task<List<Genero>> ListarAsync();

    /// <summary>O gênero do id; erro 105 se não existir.</summary>
    Task<Genero> BuscarPorIdAsync(int id);

    /// <summary>Grava e devolve o gênero com o Id gerado; erro 107 se o nome já existir.</summary>
    Task<Genero> InserirAsync(Genero genero);

    /// <summary>Altera e devolve o gênero; erros 105 e 107.</summary>
    Task<Genero> AlterarAsync(Genero genero);

    /// <summary>Exclui o gênero; erros 105 e 108 (existem jogos com o gênero).</summary>
    Task ExcluirAsync(int id);
}
