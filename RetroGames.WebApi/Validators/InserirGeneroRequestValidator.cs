using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

/// <summary>Formato dos dados de inclusão de gênero. Não consulta o banco.</summary>
public class InserirGeneroRequestValidator : AbstractValidator<InserirGeneroRequestApiModel>
{
    public InserirGeneroRequestValidator()
    {
        // no_genero é VARCHAR(100).
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres.");
    }
}
