using SearchService.Eventos;

namespace SearchService.Enderecos
{

    public class Local
    {
        public string? Id { get; set; }
        public string? nome { get; set; }
        public int? capacidade { get; set; }
        public Endereco? endereco { get; set; }
        public Assento? assento { get; set; }    

        public Local() { }

        public Local(string Id, string nome, Endereco endereco, int capacidade)
        {
            this.Id = Id;
            this.nome = nome;
            this.endereco = endereco;
            this.capacidade = capacidade;
        }
    }

    public class LocalDto
    {
        public string? Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Capacidade { get; set; }
        public string Logradouro { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;

        public string Pais { get; set; } = string.Empty;
    }
}
