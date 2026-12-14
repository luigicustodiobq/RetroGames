namespace RetroGames.WebApi.ApiModels;

/// <summary>Corpo de POST /api/Genero. O formato é conferido pelo validator.</summary>
public class InserirGeneroRequestApiModel
{
    public string? Nome { get; set; }
}
