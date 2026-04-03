<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import type { Pedido } from '~/types/models'

const { apiFetch } = useApi()
const { isAuthenticated, username, loadAuthState } = useAuth()

const pedidos = ref<Pedido[]>([])
const loading = ref(true)
const error = ref<string | null>(null)

const filteredPedidos = computed(() =>
  pedidos.value.filter((p) => p.username === username.value),
)

const loadOrders = async () => {
  try {
    const response = await apiFetch('/Pedidos_Get')
    if (!response.ok) throw new Error(response.statusText)

    const data = await response.json()
    if (!Array.isArray(data.pedidos)) throw new Error('Unexpected response format')

    pedidos.value = data.pedidos
  } catch {
    error.value = 'Failed to load pedidos'
  } finally {
    loading.value = false
  }
}

onMounted(async () => {
  loadAuthState()
  if (isAuthenticated.value) await loadOrders()
  else loading.value = false
})
</script>

<template>
  <div class="container">
    <h1 class="header">Orders</h1>

    <template v-if="!isAuthenticated">
      <p>
        <NuxtLink to="/accounts/login">Log in to see your orders</NuxtLink>
      </p>
    </template>

    <template v-else>
      <p v-if="loading">Loading your orders...</p>
      <p v-else-if="error" class="error-message">{{ error }}</p>

      <template v-else-if="pedidos.length === 0">
        <p>You have no orders yet.</p>
      </template>

      <div v-else class="orders-section">
        <h2>Your Orders:</h2>
        <ul class="orders-list">
          <li v-for="pedido in filteredPedidos" :key="pedido.id" class="order-item">
            <p><strong>Order ID:</strong> {{ pedido.id }}</p>
            <p><strong>Dish Number:</strong> {{ pedido.dishNumber }}</p>
            <p><strong>Restaurant Id:</strong> {{ pedido.restaurantId }}</p>
            <p><strong>Price:</strong> {{ pedido.price }}€</p>
          </li>
        </ul>
      </div>
    </template>
  </div>
</template>

<style scoped>
.container {
  max-width: 800px;
  margin: 0 auto;
  padding: 20px;
  background-color: #efefef;
  border-radius: 8px;
}

.header {
  color: #ff9600;
  text-align: center;
  font-size: 3rem;
  font-weight: bold;
  padding: 20px;
  letter-spacing: 2px;
  text-transform: uppercase;
}

.orders-section {
  margin-top: 20px;
}

.orders-list {
  list-style-type: none;
  padding: 0;
}

.order-item {
  background-color: white;
  padding: 15px;
  margin-bottom: 15px;
  border: 1px solid #ff9600;
  border-radius: 5px;
  transition: box-shadow 0.3s;
}

.order-item:hover {
  box-shadow: 0 4px 20px rgba(255, 150, 0, 0.2);
}

.error-message {
  color: red;
  font-weight: bold;
  text-align: center;
}

p {
  font-size: 1.2rem;
  color: #333;
}

strong {
  color: #ff9600;
}
</style>
