namespace RetroGames.Model.Model;

public class ItemPedido
{
    public int IdPedido { get; set; }
    public int IdJogo { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoPago { get; set; }
}