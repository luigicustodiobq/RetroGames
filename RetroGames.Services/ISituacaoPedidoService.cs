using RetroGames.Model.Model;

namespace RetroGames.Services;

/// <summary>Consulta das situações de pedido (somente leitura).</summary>
public interface ISituacaoPedidoService
{
    Task<List<SituacaoPedido>> ListarAsync();
}
