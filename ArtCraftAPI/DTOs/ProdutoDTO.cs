using System.ComponentModel.DataAnnotations;

namespace ArtCraftAPI.DTOs
{
    public class ProdutoDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A receita é obrigatoria")]
        public ReceitaDTO Receita { get; set; } = null!;

        [Required(ErrorMessage = "O SKU é obrigatório.")]
        [StringLength(50, ErrorMessage = "O SKU deve ter no máximo 50 caracteres.")]
        public string SKU { get; set; } = string.Empty;

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        public string Categoria { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
        public string? Descricao { get; set; }

        public string? Imagem { get; set; }

        [Range(0.001, double.MaxValue, ErrorMessage = "O peso líquido deve ser maior que zero.")]
        public decimal PesoLiquido { get; set; }

        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço  deve ser maior que zero.")]
        public decimal Preco { get; set; }

        public bool Ativo { get; set; } = true;
    }
}

