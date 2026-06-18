namespace SistemaConfeitaria.Models
{
    public class Doce
    {
        public int DoceId { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }
    }
}
