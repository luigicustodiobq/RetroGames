using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

/// <summary>Situações de pedido, usadas no filtro e na troca de situação da gestão de pedidos (C07).</summary>
[Authorize(Policy = Politicas.SomenteAdministrador)]
[ApiController]
[Route("api/[controller]")]
public class SituacaoPedidoController : ControllerBase
{
    private readonly ISituacaoPedidoService situacaoPedidoService;

    public SituacaoPedidoController(ISituacaoPedidoService situacaoPedidoService)
    {
        this.situacaoPedidoService = situacaoPedidoService;
    }

    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarSituacaoPedidoResponseApiModel>>>> Listar()
    {
        var situacoes = await situacaoPedidoService.ListarAsync();
        var resposta = situacoes.Select(situacao => situacao.ParaResponse()).ToList();
        return Ok(new RetroGamesResponseApiModel<List<ListarSituacaoPedidoResponseApiModel>>(resposta));
    }
}
