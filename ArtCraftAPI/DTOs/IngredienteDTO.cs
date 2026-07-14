using System.ComponentModel.DataAnnotations;

namespace ArtCraftAPI.DTOs
{
    public class IngredienteDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do item é obrigatório.")]
        [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "A unidade de medida é obrigatória.")]
        [StringLength(10, ErrorMessage = "A unidade deve ter no máximo 10 caracteres.")]
        public string Unidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "O fornecedor é obrigatório.")]
        public string Fornecedor { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(0, double.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
        public decimal Quantidade { get; set; }

        [Required(ErrorMessage = "A data de validade é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime Validade { get; set; }
    }
}
