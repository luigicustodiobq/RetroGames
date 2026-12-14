using RetroGames.Services.ServiceModels;

namespace RetroGames.Services;

/// <summary>Regras de negócio do Módulo de Compras.</summary>
public interface IPedidoService
{
    /// <summary>
    /// C04: grava o pedido do usuário logado, com os preços do banco, e baixa o estoque,
    /// tudo numa transação. Erros 110 (jogo indisponível) e 111 (estoque insuficiente).
    /// </summary>
    Task<PedidoDetalheServiceModel> FinalizarCompraAsync(IReadOnlyCollection<ItemCompraServiceModel> itens);

    /// <summary>
    /// C05: só os pedidos do usuário logado, do mais recente para o mais antigo,
    /// com a descrição da situação e os itens (nome do jogo, quantidade e preço pago).
    /// </summary>
    Task<List<PedidoDetalheServiceModel>> ListarMeusPedidosAsync();

    /// <summary>
    /// C06: detalhe de um pedido. O cliente só vê os próprios pedidos; o administrador vê qualquer um.
    /// Erros 109 (não existe) e 113 (pedido de outro cliente).
    /// </summary>
    Task<PedidoDetalheServiceModel> BuscarPorIdAsync(int id);

    /// <summary>
    /// C07: todos os pedidos (administrador), do mais recente para o mais antigo,
    /// opcionalmente só os de uma situação. Erro 112 se a situação do filtro não existir.
    /// </summary>
    Task<List<PedidoDetalheServiceModel>> ListarAsync(int? idSituacaoPedido);

    /// <summary>C07: muda a situação de um pedido (administrador). Erros 109 e 112.</summary>
    Task<PedidoDetalheServiceModel> AlterarSituacaoAsync(int id, int idSituacaoPedido);
}
