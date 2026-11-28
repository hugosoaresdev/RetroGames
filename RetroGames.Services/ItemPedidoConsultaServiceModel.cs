namespace RetroGames.Services;

public class ItemPedidoConsultaServiceModel
{
    public int IdJogo { get; set; }
    public string NomeJogo { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoPago { get; set; }
}