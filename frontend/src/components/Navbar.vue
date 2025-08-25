<template>
  <nav class="navbar">
    <div class="navbar-container">
      <div class="navbar-brand">
        <!-- <img src="/logo.png" alt="agro" class="logo" /> -->
        <span class="brand-text">agro System</span>
      </div>
      
      <div class="navbar-menu">
        <router-link to="/" class="nav-item" :class="{ active: $route.path === '/' }">
          <i class="icon-dashboard"></i>
          Dashboard
        </router-link>
        
        <router-link to="/fazendas" class="nav-item" :class="{ active: $route.path === '/fazendas' }">
          <i class="icon-farm"></i>
          Fazendas
        </router-link>
        
        <router-link to="/safras" class="nav-item" :class="{ active: $route.path === '/safras' }">
          <i class="icon-harvest"></i>
          Safras
        </router-link>
        
        <router-link to="/atividades" class="nav-item" :class="{ active: $route.path === '/atividades' }">
          <i class="icon-activity"></i>
          Atividades
        </router-link>
        
        <router-link to="/fiscal" class="nav-item" :class="{ active: $route.path === '/fiscal' }">
          <i class="icon-document"></i>
          Fiscal
        </router-link>
      </div>
      
      <div class="navbar-user">
        <div class="user-info">
          <span class="user-name">Usuário Demo</span>
          <div class="user-avatar">UD</div>
        </div>
      </div>
    </div>
  </nav>
</template>

<script setup lang="ts">
// Lógica do componente Navbar
</script>

<style scoped>
.navbar {
  background: #ffffff;
  border-bottom: 1px solid #e5e7eb;
  height: 70px;
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 1000;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.navbar-container {
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 100%;
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 24px;
}

.navbar-brand {
  display: flex;
  align-items: center;
  gap: 12px;
}

.logo {
  width: 32px;
  height: 32px;
}

.brand-text {
  font-size: 20px;
  font-weight: 600;
  color: #1f2937;
}

.navbar-menu {
  display: flex;
  align-items: center;
  gap: 8px;
}

.nav-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 16px;
  border-radius: 8px;
  text-decoration: none;
  color: #6b7280;
  font-weight: 500;
  transition: all 0.2s ease;
}

.nav-item:hover {
  background: #f3f4f6;
  color: #374151;
}

.nav-item.active {
  background: #10b981;
  color: white;
}

.navbar-user {
  display: flex;
  align-items: center;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
}

.user-name {
  font-weight: 500;
  color: #374151;
}

.user-avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  background: #10b981;
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  font-size: 14px;
}

/* Icons (usando pseudo-elementos para simular ícones) */
.icon-dashboard::before { content: "📊"; }
.icon-farm::before { content: "🏡"; }
.icon-harvest::before { content: "🌾"; }
.icon-activity::before { content: "📋"; }
.icon-document::before { content: "📄"; }
</style>

