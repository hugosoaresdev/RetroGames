namespace RetroGames.WebApi.ApiModels;

public class CriarPedidoResponseApiModel
{
    public int Id { get; set; }
    public DateTime DataPedido { get; set; }
    public decimal Total { get; set; }
}