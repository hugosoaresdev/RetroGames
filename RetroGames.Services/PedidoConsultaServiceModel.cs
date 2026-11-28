namespace RetroGames.Services;

public class PedidoConsultaServiceModel
{
    public int Id { get; set; }
    public DateTime DataPedido { get; set; }
    public decimal Total { get; set; }
    public string Situacao { get; set; } = string.Empty;
    public List<ItemPedidoConsultaServiceModel> Itens { get; set; } = new();
}