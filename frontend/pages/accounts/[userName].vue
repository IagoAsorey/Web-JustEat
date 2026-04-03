<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import type { User } from '~/types/models'

const route = useRoute()
const router = useRouter()
const { logout, username, loadAuthState } = useAuth()
const { apiFetch } = useApi()

const user = ref<User | null>(null)
const errorMessage = ref('')

const profileParam = computed(() => String(route.params.userName ?? ''))

const usernameInitial = computed(() =>
  user.value?.username ? user.value.username.charAt(0).toUpperCase() : '',
)

const loadUserInfo = async () => {
  const name = profileParam.value || username.value
  if (!name) {
    errorMessage.value = 'No user'
    return
  }

  try {
    const response = await apiFetch(`/User/${encodeURIComponent(name)}`)
    if (!response.ok) throw new Error('Failed to load user data')

    user.value = await response.json()
  } catch (err) {
    errorMessage.value = err instanceof Error ? err.message : 'Error'
  }
}

const handleLogout = () => {
  logout()
  router.push('/accounts/login')
}

onMounted(async () => {
  loadAuthState()
  await loadUserInfo()
})
</script>

<template>
  <div class="user-container">
    <h1>Welcome to Your Profile</h1>
    <div v-if="user" class="user-card">
      <div class="user-info">
        <div class="username-initial">{{ usernameInitial }}</div>
        <div class="user-details">
          <p><strong>Username:</strong> {{ user.username }}</p>
          <p><strong>Email:</strong> {{ user.email }}</p>
        </div>
      </div>
    </div>

    <p v-if="errorMessage" class="error-message">{{ errorMessage }}</p>

    <button type="button" class="logout-button" @click="handleLogout">Logout</button>
  </div>
</template>

<style scoped>
h1 {
  color: #000000;
  font-size: 2em;
  margin-bottom: 20px;
}

.user-container {
  font-family: Arial, sans-serif;
  display: flex;
  flex-direction: column;
  align-items: center;
  background-color: #efefef;
  padding: 40px 20px;
  min-height: 100vh;
}
.user-card {
  background-color: #ffffff;
  border-radius: 12px;
  box-shadow: 0px 8px 16px 0px rgba(0, 0, 0, 0.2);
  width: 350px;
  padding: 20px;
  display: flex;
  align-items: center;
  text-align: left;
  margin-top: 10px;
  transition: transform 0.3s ease-in-out;
}
.user-card:hover {
  transform: translateY(-5px);
}
.user-info {
  display: flex;
  align-items: center;
}
.user-details p {
  color: #000000;
  margin: 5px 0;
}
.user-details p strong {
  color: #000000;
  font-size: 1.1em;
}
.username-initial {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 80px;
  height: 80px;
  background-color: #ff9600;
  color: white;
  font-size: 32px;
  font-weight: bold;
  border-radius: 50%;
  margin-right: 20px;
}

.error-message {
  color: #e74c3c;
  margin-top: 10px;
}

.logout-button {
  background-color: #ff9600;
  color: white;
  padding: 12px 30px;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  font-size: 16px;
  font-weight: bold;
  margin-top: 30px;
  transition: background-color 0.3s ease;
}
.logout-button:hover {
  background-color: #e57c00;
}
</style>
