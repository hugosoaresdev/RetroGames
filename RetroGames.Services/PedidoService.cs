using System.Transactions;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public class PedidoService : IPedidoService
{
    private readonly IRepositorySet repositorio;
    private readonly IUsuarioAtualService usuarioAtual;

    public PedidoService(
        IRepositorySet repositorio,
        IUsuarioAtualService usuarioAtual)
    {
        this.repositorio = repositorio;
        this.usuarioAtual = usuarioAtual;
    }

    public async Task<Pedido> CriarAsync(List<ItemPedido> itens)
    {
        if (!usuarioAtual.IdUsuario.HasValue)
        {
            throw new BusinessRuleException(
                BusinessErrors.USUARIO_NAO_AUTENTICADO);
        }

        if (itens is null
            || itens.Count == 0
            || itens.Any(item => item.Quantidade < 1 || item.Quantidade > 10)
            || itens.Select(item => item.IdJogo).Distinct().Count() != itens.Count)
        {
            throw new BusinessRuleException(
                BusinessErrors.PEDIDO_INVALIDO);
        }

        var pedido = new Pedido
        {
            IdUsuario = usuarioAtual.IdUsuario.Value,
            IdSituacaoPedido = SituacaoPedidoIds.Pendente,
            DataPedido = DateTime.UtcNow,
        };

        var itensPedido = new List<ItemPedido>();

        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };

        using (var transactionScope = new TransactionScope(
            TransactionScopeOption.Required,
            transactionOptions,
            TransactionScopeAsyncFlowOption.Enabled))
        {
            foreach (var item in itens)
            {
                var jogo = await repositorio.Jogo.BuscarPorIdAsync(item.IdJogo);

                if (jogo is null || !jogo.Ativo)
                {
                    throw new BusinessRuleException(
                        BusinessErrors.JOGO_NAO_COMPRAVEL);
                }

                var estoqueBaixado =
                    await repositorio.Jogo.BaixarEstoqueAsync(
                        jogo.Id,
                        item.Quantidade);

                if (!estoqueBaixado)
                {
                    throw new BusinessRuleException(
                        BusinessErrors.ESTOQUE_INSUFICIENTE);
                }

                pedido.Total += jogo.Preco * item.Quantidade;

                itensPedido.Add(new ItemPedido
                {
                    IdJogo = jogo.Id,
                    Quantidade = item.Quantidade,
                    PrecoPago = jogo.Preco,
                });
            }

            pedido.Id = await repositorio.Pedido.InserirAsync(pedido);

            foreach (var itemPedido in itensPedido)
            {
                itemPedido.IdPedido = pedido.Id;
            }

            await repositorio.ItemPedido.InserirAsync(itensPedido);

            transactionScope.Complete();
        }

        return pedido;
    }

    public async Task<List<PedidoConsultaServiceModel>> ListarMeusAsync()
    {
        if (!usuarioAtual.IdUsuario.HasValue)
        {
            throw new BusinessRuleException(
                BusinessErrors.USUARIO_NAO_AUTENTICADO);
        }

        var pedidos = await repositorio.Pedido.ListarPorUsuarioAsync(
            usuarioAtual.IdUsuario.Value);

        if (pedidos.Count == 0)
        {
            return new List<PedidoConsultaServiceModel>();
        }

        var itens = await repositorio.ItemPedido.ListarPorPedidosAsync(
            pedidos.Select(pedido => pedido.Id).ToList());

        var idsJogos = itens
            .Select(item => item.IdJogo)
            .Distinct()
            .ToList();

        var jogos = new List<Jogo>();

        if (idsJogos.Count > 0)
        {
            var resultadoJogos = await repositorio.Jogo.ListarAsync(
                null,
                null,
                idsJogos,
                true,
                1,
                idsJogos.Count);

            jogos = resultadoJogos.Jogos;
        }

        var situacoes = await repositorio.SituacaoPedido.ListarAsync();
        var jogosPorId = jogos.ToDictionary(jogo => jogo.Id);
        var situacoesPorId = situacoes.ToDictionary(
            situacao => situacao.Id);

        var itensPorPedido = itens
            .GroupBy(item => item.IdPedido)
            .ToDictionary(
                grupo => grupo.Key,
                grupo => grupo
                    .Select(item => new ItemPedidoConsultaServiceModel
                    {
                        IdJogo = item.IdJogo,
                        NomeJogo = jogosPorId[item.IdJogo].Nome,
                        Quantidade = item.Quantidade,
                        PrecoPago = item.PrecoPago,
                    })
                    .ToList());

        return pedidos
            .Select(pedido => new PedidoConsultaServiceModel
            {
                Id = pedido.Id,
                DataPedido = pedido.DataPedido,
                Total = pedido.Total,
                Situacao =
                    situacoesPorId[pedido.IdSituacaoPedido].Descricao,
                Itens = itensPorPedido[pedido.Id],
            })
            .ToList();
    }
}