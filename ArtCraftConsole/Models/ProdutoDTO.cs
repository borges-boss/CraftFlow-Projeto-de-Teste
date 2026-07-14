namespace ArtCraftConsole.DTOs;

public class ProdutoDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public ReceitaDTO Receita { get; set; } = new();
    public string SKU { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? Imagem { get; set; }
    public decimal PesoLiquido { get; set; }
    public decimal Preco { get; set; }
    public bool Ativo { get; set; } = true;
}