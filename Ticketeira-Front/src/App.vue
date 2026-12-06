<script setup lang="ts">
import { ref, watch, onMounted, onUnmounted } from 'vue'
import Events from './components/Events.vue'
import type { Evento, EventoApiResponse } from './types/Evento.ts'

const GATEWAY_URL = '/api'

const textoBusca = ref<string>('')
const listaEventos = ref<Evento[]>([])
const carregando = ref<boolean>(false)
const erroBusca = ref<string | null>(null)

let tempoEspera: ReturnType<typeof setTimeout> | null = null
let controladorRequisicao: AbortController | null = null

onMounted(() => {
  buscarEventos()
})

onUnmounted(() => {
  if (tempoEspera) clearTimeout(tempoEspera)
  if (controladorRequisicao) controladorRequisicao.abort()
})

function formatarDataMicrossegundos(micros?: number | string | null): string {
  if (!micros) return ''
  const data = new Date(Number(micros) / 1000)
  if (Number.isNaN(data.getTime())) return ''
  return data.toLocaleDateString('pt-BR', { timeZone: 'UTC' })
}

async function buscarEventos(texto: string = ''): Promise<void> {
  if (controladorRequisicao) {
    controladorRequisicao.abort()
  }
  controladorRequisicao = new AbortController()

  carregando.value = true
  erroBusca.value = null

  const termoLimpo = texto.trim()
  const url = termoLimpo
    ? `${GATEWAY_URL}/event/search?keyword=${encodeURIComponent(termoLimpo)}`
    : `${GATEWAY_URL}`

  try {
    const resposta = await fetch(url, { signal: controladorRequisicao.signal })
    if (!resposta.ok) {
      throw new Error(`Erro HTTP: ${resposta.status}`)
    }

    const dadosBrutos: EventoApiResponse[] = await resposta.json()
    const itens = Array.isArray(dadosBrutos) ? dadosBrutos : []

    listaEventos.value = itens.map((item) => ({
      id: item.evento_id,
      title: item.evento_nome ?? '',
      description: item.evento_descricao ?? '',
      data: formatarDataMicrossegundos(item.evento_data),
      local: item.local_nome ?? '',
      cidade: item.local_cidade ?? '',
      artista: item.artista_nome ?? '',
      artistaDescricao: item.artista_descricao ?? ''
    }))
  } catch (erro: unknown) {
    if (erro instanceof DOMException && erro.name === 'AbortError') {
      return
    }
    console.error('Erro ao buscar eventos:', erro)
    listaEventos.value = []
    erroBusca.value = 'Não foi possível carregar os eventos agora. Tente novamente em instantes.'
  } finally {
    if (!controladorRequisicao?.signal.aborted) {
      carregando.value = false
    }
  }
}

function limparBusca(): void {
  textoBusca.value = ''
}

watch(textoBusca, (novoValor: string) => {
  if (tempoEspera) clearTimeout(tempoEspera)

  tempoEspera = setTimeout(() => {
    buscarEventos(novoValor)
  }, 400)
})
</script>

<template>
  <div class="ticketeira-page">
    <header class="hero">
      <div class="hero-inner">
        <span class="badge">🎟️ Ingressos oficiais</span>
        <h1>Encontre shows, festivais e experiências ao vivo</h1>
        <p class="subtitle">
          Descubra os próximos eventos perto de você, busque pelo seu artista favorito ou filtre por cidade.
        </p>

        <div class="search-box" role="search">
          <span class="search-icon" aria-hidden="true">🔍</span>
          <input
            v-model="textoBusca"
            type="text"
            class="search-input"
            placeholder="Buscar por show, artista ou cidade..."
            aria-label="Buscar por show, artista ou cidade"
          />
          <button
            v-if="textoBusca"
            type="button"
            class="clear-btn"
            @click="limparBusca"
            aria-label="Limpar busca"
          >
            ✕
          </button>
        </div>
      </div>
    </header>

    <main class="container">
      <div class="section-header">
        <div>
          <h2>{{ textoBusca.trim() ? 'Resultados da busca' : 'Próximos eventos' }}</h2>
          <p v-if="!carregando && !erroBusca" class="result-count">
            {{ listaEventos.length }}
            {{ listaEventos.length === 1 ? 'evento encontrado' : 'eventos encontrados' }}
          </p>
        </div>

        <button
          v-if="textoBusca.trim()"
          type="button"
          class="secondary-btn"
          @click="limparBusca"
        >
          Ver todos os eventos
        </button>
      </div>

      <div v-if="carregando" class="state-card">
        <div class="spinner" aria-hidden="true"></div>
        <p>Carregando eventos...</p>
      </div>

      <div v-else-if="erroBusca" class="state-card state-error">
        <p>{{ erroBusca }}</p>
        <button type="button" class="primary-btn" @click="buscarEventos(textoBusca)">
          Tentar novamente
        </button>
      </div>

      <div v-else-if="listaEventos.length === 0" class="state-card">
        <p>Nenhum evento encontrado para "<strong>{{ textoBusca.trim() }}</strong>".</p>
        <button v-if="textoBusca.trim()" type="button" class="primary-btn" @click="limparBusca">
          Limpar filtro
        </button>
      </div>

      <div v-else class="lista-eventos">
        <Events
          v-for="evento in listaEventos"
          :key="evento.id"
          :title="evento.title"
          :description="evento.description"
          :data="evento.data"
          :local="evento.local"
          :cidade="evento.cidade"
          :artista="evento.artista"
          :artistaDescricao="evento.artistaDescricao"
        />
      </div>
    </main>
  </div>
</template>

<style scoped>
.ticketeira-page {
  min-height: 100vh;
  background: #0b0d14;
  color: #f4f6fb;
  font-family: Inter, system-ui, -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
}

.hero {
  background:
    radial-gradient(circle at top right, rgba(244, 63, 94, 0.22), transparent 45%),
    radial-gradient(circle at top left, rgba(99, 102, 241, 0.25), transparent 50%),
    #111522;
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);
  padding: 3.5rem 1.25rem 3rem;
}

.hero-inner {
  max-width: 820px;
  margin: 0 auto;
  text-align: center;
}

.badge {
  display: inline-block;
  padding: 0.35rem 0.85rem;
  border-radius: 999px;
  background: rgba(244, 63, 94, 0.16);
  border: 1px solid rgba(244, 63, 94, 0.35);
  color: #fda4af;
  font-size: 0.85rem;
  font-weight: 600;
  margin-bottom: 1rem;
}

h1 {
  margin: 0 0 0.75rem;
  font-size: clamp(1.85rem, 4vw, 2.85rem);
  line-height: 1.15;
  font-weight: 800;
  letter-spacing: -0.02em;
}

.subtitle {
  margin: 0 auto 2rem;
  max-width: 600px;
  color: #a3adc2;
  font-size: 1rem;
  line-height: 1.55;
}

.search-box {
  display: flex;
  align-items: center;
  gap: 0.65rem;
  background: #181d2e;
  border: 1px solid rgba(255, 255, 255, 0.14);
  border-radius: 14px;
  padding: 0.35rem 0.5rem 0.35rem 1rem;
  box-shadow: 0 14px 35px rgba(0, 0, 0, 0.35);
  transition: border-color 0.2s ease, box-shadow 0.2s ease;
}

.search-box:focus-within {
  border-color: #f43f5e;
  box-shadow: 0 0 0 4px rgba(244, 63, 94, 0.18), 0 14px 35px rgba(0, 0, 0, 0.45);
}

.search-icon {
  font-size: 1rem;
  opacity: 0.8;
}

.search-input {
  flex: 1;
  min-width: 0;
  background: transparent;
  border: none;
  outline: none;
  color: #ffffff;
  font-size: 1rem;
  padding: 0.7rem 0.25rem;
}

.search-input::placeholder {
  color: #7c869d;
}

.clear-btn {
  background: rgba(255, 255, 255, 0.08);
  color: #cbd5e1;
  border: none;
  border-radius: 10px;
  width: 2rem;
  height: 2rem;
  cursor: pointer;
  font-size: 0.9rem;
  transition: background 0.2s ease, color 0.2s ease;
}

.clear-btn:hover {
  background: rgba(255, 255, 255, 0.16);
  color: #ffffff;
}

.container {
  max-width: 1160px;
  margin: 0 auto;
  padding: 2.5rem 1.25rem 4rem;
}

.section-header {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 1rem;
  flex-wrap: wrap;
  margin-bottom: 1.75rem;
}

h2 {
  margin: 0;
  font-size: 1.4rem;
  font-weight: 700;
}

.result-count {
  margin: 0.3rem 0 0;
  color: #94a3b8;
  font-size: 0.92rem;
}

.lista-eventos {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 1.5rem;
}

.state-card {
  background: #121726;
  border: 1px dashed rgba(255, 255, 255, 0.14);
  border-radius: 16px;
  padding: 3rem 1.5rem;
  text-align: center;
  color: #cbd5e1;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 1rem;
}

.state-error {
  border-style: solid;
  border-color: rgba(244, 63, 94, 0.35);
  color: #fecdd3;
}

.spinner {
  width: 32px;
  height: 32px;
  border: 3px solid rgba(255, 255, 255, 0.15);
  border-top-color: #f43f5e;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

.primary-btn,
.secondary-btn {
  border-radius: 10px;
  padding: 0.65rem 1.15rem;
  font-size: 0.92rem;
  font-weight: 600;
  cursor: pointer;
  transition: transform 0.15s ease, background 0.2s ease;
}

.primary-btn {
  background: #f43f5e;
  color: #ffffff;
  border: none;
}

.primary-btn:hover {
  background: #e11d48;
  transform: translateY(-1px);
}

.secondary-btn {
  background: rgba(255, 255, 255, 0.06);
  color: #e2e8f0;
  border: 1px solid rgba(255, 255, 255, 0.12);
}

.secondary-btn:hover {
  background: rgba(255, 255, 255, 0.12);
}

@media (max-width: 640px) {
  .hero {
    padding: 2.5rem 1rem 2.25rem;
  }

  .container {
    padding: 1.75rem 1rem 3rem;
  }
}
</style>