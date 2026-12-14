using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

/// <summary>Consulta das situações de pedido, usando repositorio.SituacaoPedido.</summary>
public class SituacaoPedidoService : ISituacaoPedidoService
{
    private readonly IRepositorySet repositorio;

    public SituacaoPedidoService(IRepositorySet repositorio)
    {
        this.repositorio = repositorio;
    }

    public Task<List<SituacaoPedido>> ListarAsync()
    {
        return repositorio.SituacaoPedido.ListarAsync();
    }
}
