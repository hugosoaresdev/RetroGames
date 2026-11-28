using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Model.Model;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidoController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidoController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<
        RetroGamesResponseApiModel<CriarPedidoResponseApiModel>>>
        CriarAsync([FromBody] CriarPedidoRequestApiModel requisicao)
    {
        var itens = requisicao.Itens
            .Select(item => new ItemPedido
            {
                IdJogo = item.IdJogo,
                Quantidade = item.Quantidade,
            })
            .ToList();

        var pedido = await _pedidoService.CriarAsync(itens);

        return Ok(
            new RetroGamesResponseApiModel<CriarPedidoResponseApiModel>
            {
                ResponseCode = ResponseCodes.SUCESSO,
                Data = new CriarPedidoResponseApiModel
                {
                    Id = pedido.Id,
                    DataPedido = pedido.DataPedido,
                    Total = pedido.Total,
                },
            });
    }

    [Authorize]
    [HttpGet("meus")]
    public async Task<ActionResult<
        RetroGamesResponseApiModel<List<PedidoResponseApiModel>>>>
        ListarMeusAsync()
    {
        var pedidos = await _pedidoService.ListarMeusAsync();

        var resposta = pedidos
            .Select(pedido => new PedidoResponseApiModel
            {
                Id = pedido.Id,
                DataPedido = pedido.DataPedido,
                Total = pedido.Total,
                Situacao = pedido.Situacao,
                Itens = pedido.Itens
                    .Select(item => new ItemPedidoResponseApiModel
                    {
                        IdJogo = item.IdJogo,
                        NomeJogo = item.NomeJogo,
                        Quantidade = item.Quantidade,
                        PrecoPago = item.PrecoPago,
                    })
                    .ToList(),
            })
            .ToList();

        return Ok(
            new RetroGamesResponseApiModel<List<PedidoResponseApiModel>>
            {
                ResponseCode = ResponseCodes.SUCESSO,
                Data = resposta,
            });
    }
}