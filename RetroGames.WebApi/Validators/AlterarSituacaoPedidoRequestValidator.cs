using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

/// <summary>
/// Formato da troca de situação do pedido. Se a situação existe é regra de negócio
/// (erro 112, conferido no PedidoService), não formato.
/// </summary>
public class AlterarSituacaoPedidoRequestValidator : AbstractValidator<AlterarSituacaoPedidoRequestApiModel>
{
    public AlterarSituacaoPedidoRequestValidator()
    {
        RuleFor(x => x.IdSituacaoPedido)
            .GreaterThan(0).WithMessage("Informe a situação do pedido.");
    }
}
