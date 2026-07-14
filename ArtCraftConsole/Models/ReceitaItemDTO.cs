using ArtCraftConsole.Enums;

namespace ArtCraftConsole.DTOs;

public class ReceitaItemDTO
{
    public int Id { get; set; }
    public int IngredienteId { get; set; }
    public IngredienteDTO? Ingrediente { get; set; }
    public decimal Quantidade { get; set; }
    public UnidadeMedida Unidade { get; set; }
}