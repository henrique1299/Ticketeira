using SearchService.Enderecos;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace SearchService.Eventos
{
    public class Evento
    {
        public string Id { get; set; }
        public Dados_Evento dados { get; set; }

        public Evento() { }

        public Evento(string Id, string nome, string descricao, DateTime data, Artista artista, Local local)
        {
            this.Id = Id;
            this.dados = new Dados_Evento(nome, descricao, artista, local);
        }

        public static Evento get_evento(string Id)
        {

            return null;
        }

    }
    public class EventoDto
    {
        public string Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime Data { get; set; }
    }

    public class EventoDocument
    {
        [JsonPropertyName("evento_id")]
        public string? EventoId { get; set; }

        [JsonPropertyName("evento_nome")]
        public string? EventoNome { get; set; }

        [JsonPropertyName("evento_descricao")]
        public string? EventoDescricao { get; set; }

        [JsonPropertyName("evento_data")]
        public long? EventoData { get; set; }

        [JsonPropertyName("artista_id")]
        public string? ArtistaId { get; set; }

        [JsonPropertyName("artista_nome")]
        public string? ArtistaNome { get; set; }

        [JsonPropertyName("artista_descricao")]
        public string? ArtistaDescricao { get; set; }

        [JsonPropertyName("local_id")]
        public string? LocalId { get; set; }

        [JsonPropertyName("local_nome")]
        public string? LocalNome { get; set; }

        [JsonPropertyName("local_capacidade")]
        public int? LocalCapacidade { get; set; }

        [JsonPropertyName("local_logradouro")]
        public string? LocalLogradouro { get; set; }

        [JsonPropertyName("local_numero")]
        public string? LocalNumero { get; set; }

        [JsonPropertyName("local_cidade")]
        public string? LocalCidade { get; set; }

        [JsonPropertyName("local_uf")]
        public string? LocalUf { get; set; }

        [JsonPropertyName("local_pais")]
        public string? LocalPais { get; set; }

        [JsonPropertyName("local_cep")]
        public string? LocalCep { get; set; }
    }

    public class EventoAfter
    {
        [JsonPropertyName("idevento")]
        public string IdEvento { get; set; }

        [JsonPropertyName("nomeevento")]
        public string NomeEvento { get; set; }

        [JsonPropertyName("descricaoevento")]
        public string DescricaoEvento { get; set; }

        [JsonPropertyName("nomeartista")]
        public string NomeArtista { get; set; }

        [JsonPropertyName("descricaoartista")]
        public string DescricaoArtista { get; set; }

        [JsonPropertyName("nomelocal")]
        public string NomeLocal { get; set; }

        public EventoAfter() { }
    }
}
