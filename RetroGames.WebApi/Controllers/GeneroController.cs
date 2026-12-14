using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

/// <summary>
/// Rotas de gêneros. Consulta pública; inclusão, alteração e exclusão só para o administrador (C08).
/// Sem try/catch: os erros de negócio são convertidos em resposta pelo tratamento global de exceções.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class GeneroController : ControllerBase
{
    private readonly IGeneroService generoService;

    public GeneroController(IGeneroService generoService)
    {
        this.generoService = generoService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarGeneroResponseApiModel>>>> Listar()
    {
        var generos = await generoService.ListarAsync();
        var resposta = generos.Select(genero => genero.ParaResponse()).ToList();
        return Ok(new RetroGamesResponseApiModel<List<ListarGeneroResponseApiModel>>(resposta));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarGeneroResponseApiModel>>> ListarPorId(int id)
    {
        var genero = await generoService.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarGeneroResponseApiModel>(genero.ParaResponse()));
    }

    /// <summary>HTTP 201 com o header Location apontando para GET /api/Genero/{id}. Erro 409 (107).</summary>
    [Authorize(Policy = Politicas.SomenteAdministrador)]
    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarGeneroResponseApiModel>>> Inserir(
        [FromBody] InserirGeneroRequestApiModel request)
    {
        var criado = await generoService.InserirAsync(request.ParaModel());
        return CreatedAtAction(
            nameof(ListarPorId),
            new { id = criado.Id },
            new RetroGamesResponseApiModel<ListarGeneroResponseApiModel>(criado.ParaResponse()));
    }

    /// <summary>Erros 404 (105) e 409 (107).</summary>
    [Authorize(Policy = Politicas.SomenteAdministrador)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarGeneroResponseApiModel>>> Alterar(
        int id, [FromBody] AlterarGeneroRequestApiModel request)
    {
        var alterado = await generoService.AlterarAsync(request.ParaModel(id));
        return Ok(new RetroGamesResponseApiModel<ListarGeneroResponseApiModel>(alterado.ParaResponse()));
    }

    /// <summary>HTTP 200 com o envelope (a API não usa 204). Erros 404 (105) e 409 (108).</summary>
    [Authorize(Policy = Politicas.SomenteAdministrador)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> Excluir(int id)
    {
        await generoService.ExcluirAsync(id);
        return Ok(new RetroGamesResponseApiModel());
    }
}
