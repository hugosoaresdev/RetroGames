using RetroGames.Model.Model;

namespace RetroGames.Repository;

public class PedidoRepository : RepositoryBase, IPedidoRepository
{
    public PedidoRepository(RepositoryConfig config)
        : base(config)
    {
    }

    public async Task<int> InserirAsync(Pedido pedido)
    {
        const string sql = @"
            INSERT INTO tb_pedido (
                co_usuario,
                co_situacao_pedido,
                dt_pedido,
                vl_total
            )
            VALUES (
                @idUsuario,
                @idSituacaoPedido,
                @dataPedido,
                @total
            );

            SELECT LAST_INSERT_ID();
        ";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@idUsuario", pedido.IdUsuario);
        AdicionarParametro(
            comando,
            "@idSituacaoPedido",
            pedido.IdSituacaoPedido);
        AdicionarParametro(comando, "@dataPedido", pedido.DataPedido);
        AdicionarParametro(comando, "@total", pedido.Total);

        var resultado = await comando.ExecuteScalarAsync();

        return Convert.ToInt32(resultado);
    }

    public async Task<List<Pedido>> ListarPorUsuarioAsync(int idUsuario)
    {
        const string sql = @"
            SELECT
                co_seq_pedido,
                co_usuario,
                co_situacao_pedido,
                dt_pedido,
                vl_total
            FROM tb_pedido
            WHERE co_usuario = @idUsuario
            ORDER BY dt_pedido DESC, co_seq_pedido DESC;
        ";

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, sql);

        AdicionarParametro(comando, "@idUsuario", idUsuario);

        var pedidos = new List<Pedido>();

        await using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            pedidos.Add(new Pedido
            {
                Id = leitor.GetInt32("co_seq_pedido"),
                IdUsuario = leitor.GetInt32("co_usuario"),
                IdSituacaoPedido =
                    leitor.GetInt32("co_situacao_pedido"),
                DataPedido = leitor.GetDateTime("dt_pedido"),
                Total = leitor.GetDecimal("vl_total"),
            });
        }

        return pedidos;
    }
}