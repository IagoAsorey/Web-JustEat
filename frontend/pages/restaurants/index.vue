<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import type { Restaurant } from '~/types/models'

const { apiFetch } = useApi()

const restaurants = ref<Restaurant[]>([])
const searchTerm = ref('')
const loading = ref(true)

const loadRestaurants = async () => {
  try {
    const response = await apiFetch('/Restaurant')
    if (!response.ok) throw new Error(response.statusText)

    const data = await response.json()
    restaurants.value = Array.isArray(data.restaurants) ? data.restaurants : []
  } catch (e) {
    console.error(e)
  } finally {
    loading.value = false
  }
}

const filteredRestaurants = computed(() => {
  if (!searchTerm.value.trim()) return restaurants.value
  const q = searchTerm.value.toLowerCase()
  return restaurants.value.filter((r) => r.name.toLowerCase().includes(q))
})

onMounted(loadRestaurants)
</script>

<template>
  <div class="container">
    <h1 class="header">Restaurants</h1>

    <input
      v-model="searchTerm"
      type="search"
      placeholder="Search by restaurant name"
      class="search-input"
      autocomplete="off"
    >

    <div v-if="loading">Cargando restaurantes...</div>

    <div v-else-if="filteredRestaurants.length > 0">
      <div class="restaurant-card" v-for="restaurant in filteredRestaurants" :key="restaurant.id">
        <NuxtLink :to="`/restaurants/${restaurant.id}`">
          <p class="restaurant-id">ID: {{ restaurant.id }}</p>
          <p class="restaurant-name">NAME: {{ restaurant.name }}</p>
          <p class="restaurant-address">ADDRESS: {{ restaurant.address }}</p>
          <p class="restaurant-stars">STARS: {{ restaurant.stars }}</p>
        </NuxtLink>
      </div>
    </div>

    <p v-else>No restaurants found.</p>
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

.search-input {
  width: 100%;
  padding: 10px;
  margin-bottom: 20px;
  border: 1px solid #ff9600;
  border-radius: 4px;
  font-size: 16px;
}
.search-input:hover {
  box-shadow: 0 4px 20px rgba(255, 150, 0, 0.2);
}

.restaurant-card {
  background-color: white;
  padding: 15px;
  margin-bottom: 15px;
  border: 1px solid #ff9600;
  border-radius: 5px;
  transition: box-shadow 0.3s;
}
.restaurant-card:hover {
  background-color: #e57c00;
  color: #ffffff;
}

.restaurant-id,
.restaurant-name,
.restaurant-address,
.restaurant-stars {
  margin: 5px 0;
}
</style>
