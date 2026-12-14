using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

/// <summary>Conversões entre a entidade Genero e os ApiModels.</summary>
public static class GeneroMapper
{
    public static ListarGeneroResponseApiModel ParaResponse(this Genero genero)
    {
        return new ListarGeneroResponseApiModel
        {
            Id = genero.Id,
            Nome = genero.Nome
        };
    }

    public static Genero ParaModel(this InserirGeneroRequestApiModel request)
    {
        return new Genero { Nome = request.Nome ?? string.Empty };
    }

    /// <summary>O id vem da rota (PUT /api/Genero/{id}), não do corpo.</summary>
    public static Genero ParaModel(this AlterarGeneroRequestApiModel request, int id)
    {
        return new Genero { Id = id, Nome = request.Nome ?? string.Empty };
    }
}
