using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators.Pedido;

public class CriarPedidoRequestValidator
    : AbstractValidator<CriarPedidoRequestApiModel>
{
    public CriarPedidoRequestValidator()
    {
        RuleFor(requisicao => requisicao.Itens)
            .NotEmpty()
            .WithMessage("O pedido deve conter ao menos um item.");

        RuleForEach(requisicao => requisicao.Itens)
            .ChildRules(item =>
            {
                item.RuleFor(detalhe => detalhe.Quantidade)
                    .InclusiveBetween(1, 10)
                    .WithMessage(
                        "A quantidade de cada item deve estar entre 1 e 10.");
            });
    }
}