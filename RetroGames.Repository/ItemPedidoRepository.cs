using RetroGames.Model.Model;

namespace RetroGames.Repository;

public class ItemPedidoRepository : RepositoryBase, IItemPedidoRepository
{
    public ItemPedidoRepository(RepositoryConfig config)
        : base(config)
    {
    }

    public async Task InserirAsync(List<ItemPedido> itens)
    {
        if (itens.Count == 0)
        {
            return;
        }

        await using var conexao = await AbrirConexaoAsync();

        foreach (var item in itens)
        {
            const string sql = @"
                INSERT INTO tb_item_pedido (
                    co_pedido,
                    co_jogo,
                    qt_item,
                    vl_preco_pago
                )
                VALUES (
                    @idPedido,
                    @idJogo,
                    @quantidade,
                    @precoPago
                );
            ";

            await using var comando = CriarComando(conexao, sql);

            AdicionarParametro(comando, "@idPedido", item.IdPedido);
            AdicionarParametro(comando, "@idJogo", item.IdJogo);
            AdicionarParametro(comando, "@quantidade", item.Quantidade);
            AdicionarParametro(comando, "@precoPago", item.PrecoPago);

            await ExecutarGravacaoAsync(comando);
        }
    }

    public async Task<List<ItemPedido>> ListarPorPedidosAsync(
        List<int> idsPedidos)
    {
        if (idsPedidos.Count == 0)
        {
            return new List<ItemPedido>();
        }

        var parametrosIds = idsPedidos
            .Select((_, indice) => $"@idPedido{indice}")
            .ToList();

        var sql = $@"
            SELECT
                co_pedido,
                co_jogo,
                qt_item,
                vl_preco_pago
            FROM tb_item_pedido
            WHERE co_pedido IN ({string.Join(", ", parametrosIds)});
        ";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        for (var indice = 0; indice < idsPedidos.Count; indice++)
        {
            AdicionarParametro(
                comando,
                $"@idPedido{indice}",
                idsPedidos[indice]);
        }

        var itens = new List<ItemPedido>();

        await using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            itens.Add(new ItemPedido
            {
                IdPedido = leitor.GetInt32("co_pedido"),
                IdJogo = leitor.GetInt32("co_jogo"),
                Quantidade = leitor.GetInt32("qt_item"),
                PrecoPago = leitor.GetDecimal("vl_preco_pago"),
            });
        }

        return itens;
    }
}