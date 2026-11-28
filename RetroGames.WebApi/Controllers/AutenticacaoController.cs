using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Extensions;
using Microsoft.AspNetCore.Antiforgery;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoService _autenticacaoService;

    public AutenticacaoController(
        IAutenticacaoService autenticacaoService)
    {
        _autenticacaoService = autenticacaoService;
    }

    [AllowAnonymous]
    [HttpPost("cadastrar")]
    public async Task<ActionResult<
        RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>>>
        CadastrarAsync([FromBody] CadastrarClienteRequestApiModel requisicao)
    {
        var usuario = await _autenticacaoService.CadastrarClienteAsync(
            requisicao.Nome,
            requisicao.Email,
            requisicao.Senha);

        var principal = usuario.ParaClaimsPrincipal();

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return Ok(
            new RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>
            {
                ResponseCode = ResponseCodes.SUCESSO,
                Data = MontarRespostaUsuario(principal),
            });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<
        RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>>>
        LoginAsync([FromBody] LoginRequestApiModel requisicao)
    {
        var usuario = await _autenticacaoService.AutenticarAsync(
            requisicao.Email,
            requisicao.Senha);

        if (usuario is null)
        {
            return Unauthorized(
                new RetroGamesResponseApiModel<object?>
                {
                    ResponseCode =
                        ResponseCodes.CREDENCIAIS_INVALIDAS.Code,
                    ErrorMessage =
                        ResponseCodes.CREDENCIAIS_INVALIDAS.DefaultMessage,
                    Data = null,
                });
        }

        var principal = usuario.ParaClaimsPrincipal();

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return Ok(
            new RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>
            {
                ResponseCode = ResponseCodes.SUCESSO,
                Data = MontarRespostaUsuario(principal),
            });
    }

    [AllowAnonymous]
    [HttpGet("csrf")]
    public ActionResult<RetroGamesResponseApiModel<object?>> ObterTokenCsrf(
        [FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);

        Response.Cookies.Append(
            "XSRF-TOKEN",
            tokens.RequestToken!,
            new CookieOptions
            {
                HttpOnly = false,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
            });

        return Ok(
            new RetroGamesResponseApiModel<object?>
            {
                ResponseCode = ResponseCodes.SUCESSO,
                Data = null,
            });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<RetroGamesResponseApiModel<object?>>>
        LogoutAsync()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Ok(
            new RetroGamesResponseApiModel<object?>
            {
                ResponseCode = ResponseCodes.SUCESSO,
                Data = null,
            });
    }

    [Authorize]
    [HttpGet("eu")]
    public ActionResult<
        RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>>
        Eu()
    {
        return Ok(
            new RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>
            {
                ResponseCode = ResponseCodes.SUCESSO,
                Data = MontarRespostaUsuario(User),
            });
    }

    private static UsuarioLogadoResponseApiModel MontarRespostaUsuario(
        ClaimsPrincipal usuario)
    {
        return new UsuarioLogadoResponseApiModel
        {
            Id = usuario.ObterIdUsuario(),
            Nome = usuario.FindFirst(ClaimTypes.Name)?.Value
                ?? string.Empty,
            Email = usuario.FindFirst(ClaimTypes.Email)?.Value
                ?? string.Empty,
            Perfil = usuario.FindFirst(ClaimTypes.Role)?.Value
                ?? string.Empty,
        };
    }
}