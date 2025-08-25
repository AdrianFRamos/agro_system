<template>
  <div class="dashboard">
    <div class="dashboard-header">
      <h1>Dashboard</h1>
      <p>Visão geral das suas operações agrícolas</p>
    </div>
    
    <div class="stats-grid">
      <div class="stat-card">
        <div class="stat-icon">🏡</div>
        <div class="stat-content">
          <h3>{{ stats.totalFarms }}</h3>
          <p>Fazendas</p>
        </div>
      </div>
      
      <div class="stat-card">
        <div class="stat-icon">📏</div>
        <div class="stat-content">
          <h3>{{ stats.totalArea }} ha</h3>
          <p>Área Total</p>
        </div>
      </div>
      
      <div class="stat-card">
        <div class="stat-icon">🌾</div>
        <div class="stat-content">
          <h3>{{ stats.activeCrops }}</h3>
          <p>Safras Ativas</p>
        </div>
      </div>
      
      <div class="stat-card">
        <div class="stat-icon">📋</div>
        <div class="stat-content">
          <h3>{{ stats.pendingActivities }}</h3>
          <p>Atividades Pendentes</p>
        </div>
      </div>
    </div>
    
    <div class="dashboard-content">
      <div class="recent-activities">
        <h2>Atividades Recentes</h2>
        <div class="activity-list">
          <div v-for="activity in recentActivities" :key="activity.id" class="activity-item">
            <div class="activity-icon">{{ activity.icon }}</div>
            <div class="activity-details">
              <h4>{{ activity.name }}</h4>
              <p>{{ activity.description }}</p>
              <span class="activity-date">{{ activity.date }}</span>
            </div>
            <div class="activity-status" :class="activity.status">
              {{ activity.statusText }}
            </div>
          </div>
        </div>
      </div>
      
      <div class="weather-widget">
        <h2>Clima</h2>
        <div class="weather-info">
          <div class="weather-current">
            <div class="weather-icon">☀️</div>
            <div class="weather-temp">28°C</div>
          </div>
          <div class="weather-details">
            <p>Ensolarado</p>
            <p>Umidade: 65%</p>
            <p>Vento: 12 km/h</p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'

interface Stats {
  totalFarms: number
  totalArea: number
  activeCrops: number
  pendingActivities: number
}

interface Activity {
  id: number
  name: string
  description: string
  date: string
  status: string
  statusText: string
  icon: string
}

const stats = ref<Stats>({
  totalFarms: 0,
  totalArea: 0,
  activeCrops: 0,
  pendingActivities: 0
})

const recentActivities = ref<Activity[]>([
  {
    id: 1,
    name: 'Plantio de Soja',
    description: 'Fazenda São João - Talhão 01',
    date: '2 horas atrás',
    status: 'completed',
    statusText: 'Concluída',
    icon: '🌱'
  },
  {
    id: 2,
    name: 'Aplicação de Herbicida',
    description: 'Fazenda Santa Maria - Talhão 03',
    date: '1 dia atrás',
    status: 'pending',
    statusText: 'Pendente',
    icon: '🚜'
  },
  {
    id: 3,
    name: 'Colheita de Milho',
    description: 'Fazenda Boa Vista - Talhão 02',
    date: '3 dias atrás',
    status: 'in-progress',
    statusText: 'Em Andamento',
    icon: '🌽'
  }
])

const loadStats = async () => {
  try {
    // Simular carregamento de dados da API
    stats.value = {
      totalFarms: 3,
      totalArea: 1250,
      activeCrops: 5,
      pendingActivities: 12
    }
  } catch (error) {
    console.error('Erro ao carregar estatísticas:', error)
  }
}

onMounted(() => {
  loadStats()
})
</script>

<style scoped>
.dashboard {
  padding: 24px;
  max-width: 1200px;
  margin: 0 auto;
}

.dashboard-header {
  margin-bottom: 32px;
}

.dashboard-header h1 {
  font-size: 32px;
  font-weight: 700;
  color: #1f2937;
  margin: 0 0 8px 0;
}

.dashboard-header p {
  color: #6b7280;
  font-size: 16px;
  margin: 0;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 24px;
  margin-bottom: 32px;
}

.stat-card {
  background: white;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e5e7eb;
  display: flex;
  align-items: center;
  gap: 16px;
}

.stat-icon {
  font-size: 32px;
  width: 60px;
  height: 60px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #f0fdf4;
  border-radius: 12px;
}

.stat-content h3 {
  font-size: 28px;
  font-weight: 700;
  color: #1f2937;
  margin: 0 0 4px 0;
}

.stat-content p {
  color: #6b7280;
  font-size: 14px;
  margin: 0;
}

.dashboard-content {
  display: grid;
  grid-template-columns: 2fr 1fr;
  gap: 24px;
}

.recent-activities,
.weather-widget {
  background: white;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #e5e7eb;
}

.recent-activities h2,
.weather-widget h2 {
  font-size: 20px;
  font-weight: 600;
  color: #1f2937;
  margin: 0 0 20px 0;
}

.activity-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.activity-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background: #f9fafb;
  border-radius: 8px;
}

.activity-icon {
  font-size: 24px;
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: white;
  border-radius: 8px;
}

.activity-details {
  flex: 1;
}

.activity-details h4 {
  font-size: 16px;
  font-weight: 600;
  color: #1f2937;
  margin: 0 0 4px 0;
}

.activity-details p {
  color: #6b7280;
  font-size: 14px;
  margin: 0 0 4px 0;
}

.activity-date {
  color: #9ca3af;
  font-size: 12px;
}

.activity-status {
  padding: 4px 12px;
  border-radius: 20px;
  font-size: 12px;
  font-weight: 500;
}

.activity-status.completed {
  background: #d1fae5;
  color: #065f46;
}

.activity-status.pending {
  background: #fef3c7;
  color: #92400e;
}

.activity-status.in-progress {
  background: #dbeafe;
  color: #1e40af;
}

.weather-info {
  display: flex;
  align-items: center;
  gap: 16px;
}

.weather-current {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
}

.weather-icon {
  font-size: 48px;
}

.weather-temp {
  font-size: 24px;
  font-weight: 700;
  color: #1f2937;
}

.weather-details p {
  margin: 4px 0;
  color: #6b7280;
  font-size: 14px;
}

@media (max-width: 768px) {
  .dashboard-content {
    grid-template-columns: 1fr;
  }
  
  .stats-grid {
    grid-template-columns: 1fr;
  }
}
</style>

