using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

/// <summary>Conversões entre a entidade SituacaoPedido e os ApiModels.</summary>
public static class SituacaoPedidoMapper
{
    public static ListarSituacaoPedidoResponseApiModel ParaResponse(this SituacaoPedido situacao)
    {
        return new ListarSituacaoPedidoResponseApiModel
        {
            Id = situacao.Id,
            Descricao = situacao.Descricao
        };
    }
}
