using Dapper;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Elastic.Transport;
using Npgsql;
using SearchService.Enderecos;
using SearchService.Eventos;
using StackExchange.Redis;
using System.Collections.Generic;
using System.Net.Mime;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading.Tasks;

namespace SearchService.BancoDeDados
{
    public class PostgreDB
    {
        private static readonly string _connectionString = "Host=postgres;Port=5432;Database=ticketeira_db;Username=postgres;Password=pF*vitEA0z*xZ-ENF91a";

        private static ElasticsearchClientSettings settings = new ElasticsearchClientSettings(new Uri("http://elasticsearch:9200"))
            .Authentication(new BasicAuthentication("elastic", "pF*vitEA0z*xZ-ENF91a"))
            .ServerCertificateValidationCallback((sender, cert, chain, errors) => true)
            .DefaultIndex("ticketeira_public_evento_artista");

        private static NpgsqlConnection connect() => new NpgsqlConnection(_connectionString);

        private static readonly Lazy<ConnectionMultiplexer> LazyConnection =
        new Lazy<ConnectionMultiplexer>(() =>
        {
            return ConnectionMultiplexer.Connect("redis:6379");
        });

        public static ConnectionMultiplexer RedisConnection => LazyConnection.Value;

        public PostgreDB()
        {

        }

        public static async Task<string> GetEventoById(int event_id)
        {
            IDatabase dbRedis = RedisConnection.GetDatabase();

            string valorChave = await dbRedis.StringGetAsync(event_id.ToString());

            if (!string.IsNullOrEmpty(valorChave))
            {
                return "Redis: " + valorChave;
            }

            using var connection = connect();

            string sql = @"
                SELECT 
                    eventos.id AS Id, 
                    eventos.nome AS Nome, 
                    eventos.descricao AS Descricao, 
                    TO_CHAR(eventos.data, 'YYYY-MM-DD') AS Data,
                    artista.id AS Id,
                    artista.nome AS Nome, 
                    artista.descricao AS Descricao,
                    local.id AS Id,
                    local.nome AS Nome, 
                    local.cidade AS Cidade
                FROM eventos eventos
                INNER JOIN Artistas artista ON eventos.artista = artista.id
                INNER JOIN Locais local ON eventos.local = local.id
                WHERE eventos.id = @Id
            ";

            var resultado = await connection.QueryAsync<EventoDto, ArtistaDto, LocalDto, Evento>(
                sql,
                (eventoDto, artistaDto, localDto) =>
                {
                    return new Evento(
                        eventoDto.Id, 
                        eventoDto.Nome, 
                        eventoDto.Descricao,
                        eventoDto.Data, 
                        new Artista(artistaDto.Nome, artistaDto.Descricao), 
                        new Local(
                            localDto.Id, 
                            localDto.Nome, 
                            new Endereco(
                                localDto.Logradouro, 
                                localDto.Numero, 
                                localDto.Cidade,
                                localDto.Estado, 
                                localDto.Pais, 
                                new CEP(localDto.Cep)
                            ), 
                            localDto.Capacidade
                        )
                    );
                },
                new { Id = event_id },
                splitOn: "Id,Id"
            );

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            string jsonString = JsonSerializer.Serialize(resultado, options);

            dbRedis.StringSet(event_id.ToString(), jsonString);

            return jsonString;
        }

        public static async Task<string> GetEventoByName(string keyword = "", int pagina = 0, int tamanho = 10)
        {

            var client = new ElasticsearchClient(settings);

            var response = await client.SearchAsync<EventoDocument>(s => s
                .Indices("ticketeira_public_evento_artista")
                .From(pagina * tamanho)
                .Size(tamanho)
                .Query(q => q
                    .QueryString(qs => qs
                        .Query(string.IsNullOrWhiteSpace(keyword) ? "*" : $"*{keyword}*")
                        .Fields(new[]
                        {
                            "evento_nome",
                            "artista_nome",
                            "evento_descricao",
                            "artista_descricao"
                        })
                    )
                )
            );

            if (!response.IsValidResponse || !response.Hits.Any())
                return "[]";

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var resultados = response.Hits.Select(h => h.Source).ToList();
            return JsonSerializer.Serialize(resultados, options);

        }

        public static async Task<string> GetEventos(int pagina = 0, int tamanho = 10)
        {
            var client = new ElasticsearchClient(settings);

            var response = await client.SearchAsync<EventoDocument>(s => s
                .Indices("ticketeira_public_evento_artista")
                .From(pagina * tamanho)
                .Size(tamanho)
                .Query(q => q
                    .QueryString(qs => qs
                        .Query("*")
                        .Fields(new[]
                        {
                            "evento_nome",
                            "artista_nome",
                            "evento_descricao",
                            "artista_descricao"
                        })
                    )
                )
            );

            if (!response.IsValidResponse || !response.Hits.Any())
                return "[]";

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var resultados = response.Hits.Select(h => h.Source).ToList();
            return JsonSerializer.Serialize(resultados, options);
        }
    
    }
}
