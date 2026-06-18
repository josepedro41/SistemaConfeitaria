using System;
using System.Linq;
using SistemaConfeitaria.Data;
using SistemaConfeitaria.Models;

namespace SistemaConfeitaria
{
    class Program
    {
        static void Main(string[] args)
        {
            using var db = new ConfeitariaContext();
            db.Database.EnsureCreated();

            if (!db.Categorias.Any())
            {
                var cat1 = new Categoria { Nome = "Bolos" };
                var cat2 = new Categoria { Nome = "Docinhos" };

                db.Categorias.AddRange(cat1, cat2);

                db.Doces.AddRange(
                    new Doce { Nome = "Bolo de Casamento", Preco = 150.0m, Categoria = cat1 },
                    new Doce { Nome = "Bolo de Cenoura", Preco = 45.0m, Categoria = cat1 },
                    new Doce { Nome = "Bolo de Chocolate", Preco = 50.0m, Categoria = cat1 },
                    new Doce { Nome = "Brigadeiro", Preco = 2.5m, Categoria = cat2 },
                    new Doce { Nome = "Beijinho", Preco = 2.5m, Categoria = cat2 }
                );

                db.SaveChanges();
            }

            Console.WriteLine("1. Consulta utilizando dados das duas classes:");
            var consulta1 = from d in db.Doces
                            join c in db.Categorias on d.CategoriaId equals c.CategoriaId
                            select new { DoceNome = d.Nome, CategoriaNome = c.Nome };

            foreach (var item in consulta1)
            {
                Console.WriteLine($"Doce: {item.DoceNome} | Categoria: {item.CategoriaNome}");
            }

            Console.WriteLine("\n2. Consulta usando funcoes de grupo:");
            var consulta2 = from d in db.Doces
                            group d by d.Categoria.Nome into g
                            select new { Categoria = g.Key, QuantidadeDeDoces = g.Count() };

            foreach (var item in consulta2)
            {
                Console.WriteLine($"Categoria: {item.Categoria} | Total de Itens: {item.QuantidadeDeDoces}");
            }

            Console.WriteLine("\n3. Consulta com filtro principal (where) e com filtro do grupo (having):");
            var consulta3 = from d in db.Doces
                            where d.Preco > 5.0m
                            group d by d.Categoria.Nome into g
                            where g.Count() >= 2
                            select new { Categoria = g.Key, MediaDePreco = g.Average(x => x.Preco) };

            foreach (var item in consulta3)
            {
                Console.WriteLine($"Categoria: {item.Categoria} | Media de Preco dos itens caros: {item.MediaDePreco:C}");
            }
        }
    }
}
