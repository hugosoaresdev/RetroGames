using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators.Autenticacao;

public class CadastrarClienteRequestValidator
    : AbstractValidator<CadastrarClienteRequestApiModel>
{
    public CadastrarClienteRequestValidator()
    {
        RuleFor(requisicao => requisicao.Nome)
            .NotEmpty()
            .WithMessage("Informe o nome.")
            .MaximumLength(180)
            .WithMessage("O nome deve ter até 180 caracteres.");

        RuleFor(requisicao => requisicao.Email)
            .NotEmpty()
            .WithMessage("Informe o e-mail.")
            .EmailAddress()
            .WithMessage("Informe um e-mail válido.")
            .MaximumLength(256)
            .WithMessage("O e-mail deve ter até 256 caracteres.");

        RuleFor(requisicao => requisicao.Senha)
            .NotEmpty()
            .WithMessage("Informe a senha.");
    }
}