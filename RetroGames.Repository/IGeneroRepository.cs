using RetroGames.Model.Model;

namespace RetroGames.Repository;

/// <summary>Acesso a dados da tabela tb_genero.</summary>
public interface IGeneroRepository
{
    /// <summary>Todos os gêneros, ordenados por nome.</summary>
    Task<List<Genero>> ListarAsync();

    /// <summary>O gênero com o id informado, ou null se não existir.</summary>
    Task<Genero?> BuscarPorIdAsync(int id);

    /// <summary>
    /// Se já existe gênero com o nome informado.
    /// <paramref name="idIgnorar"/> é usado na alteração, para não acusar o próprio gênero.
    /// </summary>
    Task<bool> ExisteComNomeAsync(string nome, int? idIgnorar = null);

    /// <summary>Se algum jogo (tb_jogo_genero) usa o gênero.</summary>
    Task<bool> PossuiJogosAsync(int idGenero);

    /// <summary>Grava um novo gênero e devolve o id gerado pelo banco.</summary>
    Task<int> InserirAsync(Genero genero);

    /// <summary>Atualiza o nome do gênero.</summary>
    Task AlterarAsync(Genero genero);

    /// <summary>Apaga o gênero pelo id.</summary>
    Task ExcluirAsync(int id);
}
