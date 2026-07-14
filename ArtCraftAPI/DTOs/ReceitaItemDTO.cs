using ArtCraftAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace ArtCraftAPI.DTOs
{
    public class ReceitaItemDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Id de ingrediente é obrigatorio")]
        public int IngredienteId { get; set; }

        public IngredienteDTO? Ingrediente { get; set; }

        [Required(ErrorMessage = "A quantidade é obrigatoria")]
        public decimal Quantidade { get; set; }

        public UnidadeMedida Unidade { get; set; }
    }
}
