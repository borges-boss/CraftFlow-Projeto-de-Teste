using ArtCraftConsole.Enums;
using System;

namespace ArtCraftConsole.DTOs;

public class IngredienteDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public UnidadeMedida Unidade { get; set; } = UnidadeMedida.Unidade;
    public string Fornecedor { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public decimal Quantidade { get; set; }
    public DateTime Validade { get; set; }
}