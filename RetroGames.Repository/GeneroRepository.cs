using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

/// <summary>
/// Todo o SQL da tabela tb_genero. Cada consulta lê uma única tabela
/// e todo valor entra como parâmetro. Não há regra de negócio aqui.
/// </summary>
public class GeneroRepository : RepositoryBase, IGeneroRepository
{
    private const string Colunas = "co_seq_genero, no_genero";

    public GeneroRepository(RepositoryConfig config) : base(config)
    {
    }

    public async Task<List<Genero>> ListarAsync()
    {
        const string sql = $"SELECT {Colunas} FROM tb_genero ORDER BY no_genero";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        await using var leitor = await comando.ExecuteReaderAsync();

        var generos = new List<Genero>();
        while (await leitor.ReadAsync())
        {
            generos.Add(Mapear(leitor));
        }
        return generos;
    }

    public async Task<Genero?> BuscarPorIdAsync(int id)
    {
        const string sql = $"SELECT {Colunas} FROM tb_genero WHERE co_seq_genero = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@id", id);
        await using var leitor = await comando.ExecuteReaderAsync();

        return await leitor.ReadAsync() ? Mapear(leitor) : null;
    }

    public async Task<bool> ExisteComNomeAsync(string nome, int? idIgnorar = null)
    {
        // Quando @idIgnorar é NULL, a segunda condição é sempre verdadeira (inclusão);
        // na alteração, ela exclui o próprio gênero da verificação.
        const string sql = """
            SELECT COUNT(*)
              FROM tb_genero
             WHERE no_genero = @nome
               AND (@idIgnorar IS NULL OR co_seq_genero <> @idIgnorar)
            """;

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@nome", nome);
        AdicionarParametro(comando, "@idIgnorar", idIgnorar);

        var quantidade = Convert.ToInt64(await comando.ExecuteScalarAsync());
        return quantidade > 0;
    }

    public async Task<bool> PossuiJogosAsync(int idGenero)
    {
        // Os jogos se ligam aos gêneros pela tabela associativa tb_jogo_genero.
        const string sql = "SELECT COUNT(*) FROM tb_jogo_genero WHERE co_genero = @idGenero";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@idGenero", idGenero);

        var quantidade = Convert.ToInt64(await comando.ExecuteScalarAsync());
        return quantidade > 0;
    }

    public async Task<int> InserirAsync(Genero genero)
    {
        const string sql = "INSERT INTO tb_genero (no_genero) VALUES (@nome)";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@nome", genero.Nome);

        await ExecutarGravacaoAsync(comando);
        return (int)comando.LastInsertedId;
    }

    public async Task AlterarAsync(Genero genero)
    {
        const string sql = "UPDATE tb_genero SET no_genero = @nome WHERE co_seq_genero = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@nome", genero.Nome);
        AdicionarParametro(comando, "@id", genero.Id);

        await ExecutarGravacaoAsync(comando);
    }

    public async Task ExcluirAsync(int id)
    {
        const string sql = "DELETE FROM tb_genero WHERE co_seq_genero = @id";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@id", id);

        await comando.ExecuteNonQueryAsync();
    }

    /// <summary>Converte a linha atual do leitor num objeto Genero, coluna por coluna.</summary>
    private static Genero Mapear(MySqlDataReader leitor)
    {
        return new Genero
        {
            Id = leitor.GetInt32(leitor.GetOrdinal("co_seq_genero")),
            Nome = leitor.GetString(leitor.GetOrdinal("no_genero"))
        };
    }
}
