using System.ComponentModel.DataAnnotations;

namespace ArtCraftAPI.DTOs
{
    public class ReceitaDTO
    {
        public int Id {  get; set; }

        [Required(ErrorMessage = "A lista de ingredientes é obrigatória.")]
        [MinLength(1, ErrorMessage = "A receita deve ter pelo menos um ingrediente.")]
        public List<ReceitaItemDTO> Itens { get; set; } = new();

        [StringLength(1000, ErrorMessage = "As observações devem ter no máximo 1000 caracteres.")]
        public string? Observacoes { get; set; }
    }
}
