namespace RetroGames.WebApi.ApiModels;

/// <summary>Situação de pedido devolvida pela API.</summary>
public class ListarSituacaoPedidoResponseApiModel
{
    public int Id { get; set; }

    public string Descricao { get; set; } = string.Empty;
}
