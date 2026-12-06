COMPOSE = docker compose

start-docker: 
	sudo systemctl start docker

up: 
	$(COMPOSE) up -d

down:
	$(COMPOSE) down


reset-password: 
	docker exec -it elasticsearch bin/elasticsearch-reset-password -u kibana_system -i pF*vitEA0z*xZ-ENF91a
redis-cache: 
	docker exec -it redis_cache redis-cli
postgres-select: 
	docker exec -it ticketeira-postgres-1 psql -U postgres -d ticketeira_db -c "SELECT * FROM ingressos LIMIT 5;"

check-connectors:
	curl -s http://localhost:8083/connectors

up-elastic:
	docker compose up -d --force-recreate elasticsearch
	curl -s -u "elastic:pF*vitEA0z*xZ-ENF91a" "http://localhost:9200/"
	curl -s -u "elastic:pF*vitEA0z*xZ-ENF91a" "http://localhost:9200/_cluster/health?pretty"

postgres-init:
	docker exec -i ticketeira-postgres-1 psql -U postgres -d ticketeira_db < init.sql
