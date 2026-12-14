namespace RetroGames.WebApi.ApiModels;

/// <summary>Corpo de PUT /api/Pedido/{id}/situacao (C07). O id do pedido vem da rota.</summary>
public class AlterarSituacaoPedidoRequestApiModel
{
    /// <summary>1 Pendente, 2 Pago, 3 Enviado ou 4 Cancelado.</summary>
    public int IdSituacaoPedido { get; set; }
}
