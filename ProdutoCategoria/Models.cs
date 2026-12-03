namespace ProdutoCategoria
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";

        public override string ToString() => Nome;
    }

    public class Atributo
    {
        public int Id { get; set; }
        public int CategoriaId { get; set; }
        public string Nome { get; set; } = "";

        public string Tipo { get; set; } = "texto";

        public bool Obrigatorio { get; set; }

        public int Ordem { get; set; }

        public List<string> Opcoes { get; set; } = new();
    }

    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public int CategoriaId { get; set; }
        public string CategoriaNome { get; set; } = "";

        public Dictionary<string, string> Valores { get; set; } = new();
    }
}
