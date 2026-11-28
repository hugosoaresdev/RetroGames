using RetroGames.Model.Model;

namespace RetroGames.Services;

public interface IPedidoService
{
    Task<Pedido> CriarAsync(List<ItemPedido> itens);
    Task<List<PedidoConsultaServiceModel>> ListarMeusAsync();
}