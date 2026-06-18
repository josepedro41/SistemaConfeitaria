using System.Collections.Generic;

namespace SistemaConfeitaria.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public string Nome { get; set; }
        public ICollection<Doce> Doces { get; set; }
    }
}
