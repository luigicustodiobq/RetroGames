using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

/// <summary>Formato dos dados de alteração de gênero (mesmas regras da inclusão).</summary>
public class AlterarGeneroRequestValidator : AbstractValidator<AlterarGeneroRequestApiModel>
{
    public AlterarGeneroRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres.");
    }
}
