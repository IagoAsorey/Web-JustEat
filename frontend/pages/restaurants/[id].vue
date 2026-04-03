<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import type { Menu, Restaurant } from '~/types/models'

const route = useRoute()
const restaurantId = computed(() => Number(route.params.id))

const { apiFetch } = useApi()
const { isAuthenticated, username, loadAuthState } = useAuth()

const restaurant = ref<Restaurant | null>(null)
const menus = ref<Menu[]>([])
const loading = ref(true)
const pageError = ref<string | null>(null)

onMounted(loadAuthState)

const registerOrder = async (menu: Menu) => {
  if (!isAuthenticated.value) {
    console.error('Debe iniciar sesión para realizar un pedido.')
    return
  }

  const pedido = {
    restaurantId: restaurantId.value,
    dishNumber: menu.dishNumber,
    username: username.value,
    price: menu.price,
  }

  try {
    const response = await apiFetch('/Pedido_Register', {
      method: 'POST',
      body: JSON.stringify({ pedido }),
    })

    if (!response.ok) throw new Error('Error al registrar el pedido')

    const data = await response.json()
    console.log('Pedido registrado:', data.message)
  } catch (err) {
    console.error(err instanceof Error ? err.message : err)
  }
}

const loadRestaurant = async () => {
  try {
    const response = await apiFetch(`/Restaurant/${restaurantId.value}`)
    if (!response.ok) {
      if (response.status === 404) {
        restaurant.value = null
        pageError.value = 'Restaurante no encontrado'
        return
      }
      throw new Error(response.statusText)
    }
    restaurant.value = await response.json()
  } catch (e) {
    console.error(e)
    pageError.value = 'Error al cargar los datos del restaurante'
  }
}

const loadMenus = async () => {
  try {
    const response = await apiFetch(`/Menu/${restaurantId.value}`)
    if (!response.ok) throw new Error(response.statusText)

    const data = await response.json()
    menus.value = Array.isArray(data.menus) ? data.menus : []
  } catch (e) {
    console.error(e)
    pageError.value = 'Error al cargar los menús'
  } finally {
    loading.value = false
  }
}

onMounted(async () => {
  await Promise.all([loadRestaurant(), loadMenus()])
})
</script>

<template>
  <div class="container">
    <h1 v-if="loading" class="loading-message">Cargando datos...</h1>
    <p v-if="pageError" class="error-message">{{ pageError }}</p>

    <template v-if="!loading && restaurant">
      <div class="restaurant-card">
        <h1 class="restaurant-title">{{ restaurant.name }}</h1>
        <p class="restaurant-id">ID: {{ restaurant.id }}</p>
        <p class="restaurant-address">Address: {{ restaurant.address }}</p>
        <p class="restaurant-stars">Stars: {{ restaurant.stars }}</p>
      </div>
    </template>

    <div v-if="!loading && menus.length > 0" class="menus-section">
      <h2 class="menus-title">Menus Available:</h2>
      <ul class="menus-list">
        <li v-for="menu in menus" :key="menu.id" class="menu-item">
          <div class="menu-card">
            <div class="menu-info">
              <strong class="menu-name">{{ menu.dishNumber }}. {{ menu.name }}</strong>
              <p class="menu-price">Price: {{ menu.price }}€</p>
            </div>

            <div class="action-section">
              <div class="dropdown relative">
                <button
                  type="button"
                  class="add-to-cart-button"
                  :disabled="!isAuthenticated"
                  @click="registerOrder(menu)"
                >
                  <span class="flex material-symbols-outlined">shopping_cart</span>
                </button>
                <div class="dropdown-content absolute right-0 mt-1 bg-white rounded shadow-lg">
                  <p v-if="!isAuthenticated" class="auth-warning">Log in to add</p>
                </div>
              </div>
            </div>
          </div>
        </li>
      </ul>
    </div>

    <p v-else-if="!loading && menus.length === 0" class="no-menus-message">
      No menus available for this restaurant.
    </p>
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

.loading-message {
  text-align: center;
  font-size: 1.5rem;
  color: #ff9600;
  font-weight: bold;
}

.error-message {
  text-align: center;
  font-size: 1.2rem;
  color: red;
  font-weight: bold;
}

.restaurant-card {
  background-color: white;
  padding: 20px;
  margin-bottom: 20px;
  border: 1px solid #ff9600;
  border-radius: 5px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  transition: box-shadow 0.3s;
}
.restaurant-card:hover {
  box-shadow: 0 4px 20px rgba(255, 150, 0, 0.2);
}

.restaurant-title {
  font-size: 2rem;
  color: #ff9600;
  text-transform: uppercase;
  margin-bottom: 10px;
}

.restaurant-id,
.restaurant-address,
.restaurant-stars {
  margin: 5px 0;
  font-size: 1rem;
}

.menus-section {
  margin-top: 40px;
}
.menus-title {
  font-size: 1.8rem;
  color: #ff9600;
  margin-bottom: 20px;
}
.menus-list {
  list-style-type: none;
  padding: 0;
}
.menu-item {
  margin-bottom: 15px;
}
.menu-card {
  background-color: white;
  padding: 15px;
  border: 1px solid #ff9600;
  border-radius: 5px;
  transition: box-shadow 0.3s;
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.menu-card:hover {
  box-shadow: 0 4px 20px rgba(255, 150, 0, 0.2);
}
.menu-name {
  font-weight: bold;
  font-size: 1.2rem;
  color: #333;
}
.menu-price {
  color: #ff9600;
  font-size: 1.1rem;
}

.add-to-cart-button {
  background-color: #ff9600;
  color: white;
  border: none;
  border-radius: 50%;
  padding: 8px;
  font-size: 1.2rem;
  cursor: pointer;
  transition: background-color 0.3s;
}
.add-to-cart-button:hover {
  background-color: #c67701;
}

.no-menus-message {
  font-size: 1.2rem;
  text-align: center;
  color: #ff9600;
}

.auth-warning {
  color: red;
  font-size: 0.9rem;
  margin-top: 5px;
}

.dropdown-content {
  display: none;
  position: absolute;
  right: 0;
  background-color: #efefef;
  min-width: 160px;
  box-shadow: 0px 8px 16px 0px rgba(0, 0, 0, 0.2);
  z-index: 1;
  border-radius: 8px;
}
.dropdown:hover .dropdown-content {
  display: block;
}
</style>
