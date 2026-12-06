#!/bin/sh
set -e

echo "1. Aguardando Kafka Connect..."
until curl -sf http://connect:8083/connectors > /dev/null; do
  sleep 3
done

echo "2. Cadastrando/Atualizando Conector Postgres..."
curl -s -X PUT http://connect:8083/connectors/postgres-evento-artista-connector/config \
  -H "Content-Type: application/json" \
  -d '{
    "connector.class": "io.debezium.connector.postgresql.PostgresConnector",
    "tasks.max": "1",
    "database.hostname": "ticketeira-postgres-1",
    "database.port": "5432",
    "database.user": "postgres",
    "database.password": "pF*vitEA0z*xZ-ENF91a",
    "database.dbname": "ticketeira_db",
    "topic.prefix": "ticketeira",
    "table.include.list": "public.evento_artista",
    "plugin.name": "pgoutput",
    "slot.name": "debezium_evento_artista_slot",
    "publication.name": "debezium_evento_artista_pub",
    "tombstones.on.delete": "false",
    "decimal.handling.mode": "double"
  }'

echo ""
echo "3. Cadastrando/Atualizando Conector Elasticsearch..."
curl -s -X PUT http://connect:8083/connectors/elasticsearch-sink-evento-artista/config \
  -H "Content-Type: application/json" \
  -d '{
    "connector.class": "io.confluent.connect.elasticsearch.ElasticsearchSinkConnector",
    "tasks.max": "1",
    "topics": "ticketeira.public.evento_artista",
    "connection.url": "http://elasticsearch:9200",
    "connection.username": "elastic",
    "connection.password": "pF*vitEA0z*xZ-ENF91a",
    "key.ignore": "false",
    "schema.ignore": "true",
    "flush.synchronously": "true",
    "transforms": "unwrap,reroute",
    "transforms.unwrap.type": "io.debezium.transforms.ExtractNewRecordState",
    "transforms.unwrap.drop.tombstones": "false",
    "transforms.reroute.type": "org.apache.kafka.connect.transforms.RegexRouter",
    "transforms.reroute.regex": ".*",
    "transforms.reroute.replacement": "ticketeira_public_evento_artista"
  }'

echo ""
echo "Concluido!"