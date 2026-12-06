export interface Evento {
  id: string
  title: string
  description: string
  local: string
  cidade: string
  artista: string
  artistaDescricao: string
  data: string
}

export interface EventoApiResponse {
  evento_id: string
  evento_nome: string
  evento_descricao: string | null
  evento_data: number
  artista_id: string
  artista_nome: string
  artista_descricao: string | null
  local_id: string
  local_nome: string
  local_capacidade: number | null
  local_logradouro: string | null
  local_numero: string | null
  local_cidade: string | null
  local_uf: string | null
  local_pais: string | null
  local_cep: string | null
}