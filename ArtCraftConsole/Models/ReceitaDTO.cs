using System.Collections.Generic;

namespace ArtCraftConsole.DTOs;

public class ReceitaDTO
{
    public int Id { get; set; }
    public List<ReceitaItemDTO> Itens { get; set; } = new();
    public string? Observacoes { get; set; }
}