<script setup lang="ts">
import { computed, onMounted } from 'vue'

const { isAuthenticated, username, loadAuthState } = useAuth()

onMounted(() => {
  loadAuthState()
})

const usernameInitial = computed(() =>
  username.value ? username.value.charAt(0).toUpperCase() : '',
)

const profilePath = computed(() =>
  username.value ? `/accounts/${encodeURIComponent(username.value)}` : '/accounts/login',
)
</script>

<template>
  <div>
    <header class="shadow-sm bg-white">
      <nav class="container mx-auto p-4 flex justify-between">
        <div class="flex items-center">
          <div class="image-section mr-4">
            <NuxtLink to="/">
              <img
                src="https://logos-marcas.com/wp-content/uploads/2021/03/Just-Eat-Simbolo.png"
                alt="JustEat"
                class="logo-image"
              >
            </NuxtLink>
          </div>
          <NuxtLink to="/" class="text-7xl text-white font-bold bg-orange-400 rounded-lg p-2">
            Just Eat
          </NuxtLink>
        </div>

        <div class="flex items-center space-x-4">
          <template v-if="isAuthenticated">
            <NuxtLink :to="profilePath" class="username-initial">{{ usernameInitial }}</NuxtLink>
          </template>
          <template v-else>
            <NuxtLink to="/accounts/login" class="p-3">
              <span class="material-symbols-outlined">login</span>
            </NuxtLink>
          </template>

          <div class="dropdown relative">
            <button type="button" class="p-3 rounded-full" aria-haspopup="true" aria-expanded="false">
              <span class="material-symbols-outlined text-black">more_vert</span>
            </button>
            <div class="dropdown-content absolute right-0 mt-1 bg-white rounded shadow-lg">
              <NuxtLink to="/restaurants" class="btn">
                <span class="align-top material-symbols-outlined">storefront</span> Restaurants
              </NuxtLink>
              <NuxtLink to="/pedidos" class="btn">
                <span class="align-top material-symbols-outlined">shopping_cart</span> Order
              </NuxtLink>
            </div>
          </div>
        </div>
      </nav>
    </header>

    <div class="container mx-auto p-4">
      <slot />
    </div>
  </div>
</template>

<style scoped>
header {
  background-color: #efefef;
}

.logo-image {
  max-width: 170px;
  max-height: 100px;
}

.username-initial {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 40px;
  height: 40px;
  background-color: #ff9600;
  color: white;
  font-size: 15px;
  font-weight: bold;
  border-radius: 50%;
  text-decoration: none;
}
.username-initial:hover {
  background-color: #e57c00;
}

.dropdown {
  position: relative;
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
.dropdown-content a {
  color: #000000;
  padding: 12px 16px;
  text-decoration: none;
  display: block;
}
.dropdown-content a:hover {
  background-color: #e57c00;
  color: #ffffff;
}
.dropdown:hover .dropdown-content {
  display: block;
}

.space-x-4 > * + * {
  margin-left: 16px;
}
</style>
