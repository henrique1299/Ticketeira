<script setup lang="ts">
import { ref } from 'vue'

defineProps<{
  id?: number | string
  title: string
  description: string
  data?: string
  local: string
  cidade: string
  artista: string
  artistaDescricao?: string
}>()

const emit = defineEmits<{
  (e: 'selecionar', id?: number | string): void
}>()

const mostrarSobreArtista = ref<boolean>(false)
</script>

<template>
  <article class="event-card">
    <div class="card-top">
      <span v-if="data" class="date-badge">📅 {{ data }}</span>
      <span v-if="cidade || local" class="location-tag">
        📍 {{ [local, cidade].filter(Boolean).join(' • ') }}
      </span>
    </div>

    <div class="card-body">
      <h3 class="event-title">{{ title }}</h3>

      <p v-if="artista" class="artist-line">
        🎤 <span>{{ artista }}</span>
        <button
          v-if="artistaDescricao"
          type="button"
          class="info-toggle"
          @click="mostrarSobreArtista = !mostrarSobreArtista"
        >
          {{ mostrarSobreArtista ? 'Ocultar bio' : 'Sobre o artista' }}
        </button>
      </p>

      <p v-if="mostrarSobreArtista && artistaDescricao" class="artist-bio">
        {{ artistaDescricao }}
      </p>

      <p v-if="description" class="event-description">
        {{ description }}
      </p>
    </div>

    <div class="card-divider" aria-hidden="true">
      <span class="cutout cutout-left"></span>
      <span class="dashed-line"></span>
      <span class="cutout cutout-right"></span>
    </div>

    <div class="card-footer">
      <span class="ticket-status">Ingressos disponíveis</span>
      <button type="button" class="buy-btn" @click="emit('selecionar', id)">
        Ver ingressos →
      </button>
    </div>
  </article>
</template>

<style scoped>
.event-card {
  position: relative;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  background: linear-gradient(180deg, #171c2e 0%, #121624 100%);
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: 18px;
  overflow: hidden;
  color: #f4f6fb;
  box-shadow: 0 12px 28px rgba(0, 0, 0, 0.28);
  transition: transform 0.22s ease, border-color 0.22s ease, box-shadow 0.22s ease;
}

.event-card:hover {
  transform: translateY(-4px);
  border-color: rgba(244, 63, 94, 0.55);
  box-shadow: 0 18px 36px rgba(0, 0, 0, 0.42);
}

.card-top {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.5rem;
  flex-wrap: wrap;
  padding: 1.1rem 1.25rem 0;
}

.date-badge {
  display: inline-flex;
  align-items: center;
  gap: 0.3rem;
  padding: 0.3rem 0.7rem;
  border-radius: 999px;
  background: rgba(244, 63, 94, 0.16);
  border: 1px solid rgba(244, 63, 94, 0.35);
  color: #fda4af;
  font-size: 0.8rem;
  font-weight: 600;
}

.location-tag {
  color: #9aa5be;
  font-size: 0.8rem;
  font-weight: 500;
  text-align: right;
}

.card-body {
  padding: 0.95rem 1.25rem 1.1rem;
  flex: 1;
}

.event-title {
  margin: 0 0 0.55rem;
  font-size: 1.2rem;
  font-weight: 700;
  line-height: 1.3;
  color: #ffffff;
}

.artist-line {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 0.5rem;
  margin: 0 0 0.7rem;
  font-size: 0.92rem;
  color: #c7d2fe;
  font-weight: 600;
}

.info-toggle {
  background: rgba(99, 102, 241, 0.16);
  border: 1px solid rgba(99, 102, 241, 0.35);
  color: #a5b4fc;
  border-radius: 6px;
  padding: 0.15rem 0.45rem;
  font-size: 0.74rem;
  font-weight: 600;
  cursor: pointer;
  transition: background 0.15s ease, color 0.15s ease;
}

.info-toggle:hover {
  background: rgba(99, 102, 241, 0.28);
  color: #ffffff;
}

.artist-bio {
  margin: 0 0 0.75rem;
  padding: 0.65rem 0.8rem;
  border-radius: 10px;
  background: rgba(255, 255, 255, 0.04);
  border-left: 3px solid #6366f1;
  color: #cbd5e1;
  font-size: 0.83rem;
  line-height: 1.45;
}

.event-description {
  margin: 0;
  color: #9ba6bd;
  font-size: 0.9rem;
  line-height: 1.5;
  display: -webkit-box;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

/* Detalhe picotado estilo ingresso */
.card-divider {
  position: relative;
  display: flex;
  align-items: center;
  height: 18px;
}

.dashed-line {
  width: 100%;
  border-top: 1px dashed rgba(255, 255, 255, 0.16);
  margin: 0 10px;
}

.cutout {
  width: 16px;
  height: 16px;
  border-radius: 50%;
  background: #0b0d14;
  border: 1px solid rgba(255, 255, 255, 0.1);
  flex-shrink: 0;
}

.cutout-left {
  margin-left: -8px;
}

.cutout-right {
  margin-right: -8px;
}

.card-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.75rem;
  padding: 0.85rem 1.25rem 1.15rem;
}

.ticket-status {
  font-size: 0.8rem;
  font-weight: 600;
  color: #34d399;
}

.buy-btn {
  background: #f43f5e;
  color: #ffffff;
  border: none;
  border-radius: 10px;
  padding: 0.55rem 0.95rem;
  font-size: 0.86rem;
  font-weight: 700;
  cursor: pointer;
  transition: background 0.2s ease, transform 0.15s ease;
}

.buy-btn:hover {
  background: #e11d48;
  transform: translateY(-1px);
}
</style>