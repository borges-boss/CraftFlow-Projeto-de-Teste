using System.ComponentModel.DataAnnotations;

namespace ArtCraftAPI.DTOs
{
    public class CompraDTO
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Os dados do produto são obrigatórios.")]
        public List<ProdutoDTO> Produto { get; set; } = new List<ProdutoDTO>();

        [Required(ErrorMessage = "Valor é obrigatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public double Valor { get; set; } = 0;

        [Required(ErrorMessage = "A data de venda é obrigatoria")]
        [DataType(DataType.Date)]
        public DateTime DataVenda { get; set; }
    }
}
