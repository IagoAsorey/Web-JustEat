<script setup lang="ts">
import { onMounted, ref } from 'vue'

const username = ref('')
const password = ref('')
const errorMessage = ref('')
const isLoading = ref(false)

const router = useRouter()
const { loadAuthState, login } = useAuth()
const { apiFetch } = useApi()

onMounted(() => {
  loadAuthState()
})

const handleLogin = async () => {
  errorMessage.value = ''
  isLoading.value = true

  try {
    const response = await apiFetch('/User', {
      method: 'POST',
      body: JSON.stringify({
        username: username.value,
        password: password.value,
      }),
    })

    if (!response.ok) throw new Error('Invalid credentials')

    await response.json()
    login(username.value)
    await router.push('/')
    window.location.reload()
  } catch (err) {
    errorMessage.value = err instanceof Error ? err.message : 'Login failed'
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <div class="login-container">
    <h2 class="login-title">Login</h2>

    <form @submit.prevent="handleLogin">
      <input id="username" v-model="username" type="text" placeholder="Username" required>
      <input id="password" v-model="password" type="password" placeholder="Password" required>
      <button type="submit" :disabled="isLoading">Login</button>
    </form>

    <p v-if="errorMessage" class="error-message">{{ errorMessage }}</p>

    <p class="signup">
      ¿You don't have an account?
      <NuxtLink to="/accounts/register">Register here</NuxtLink>
    </p>
  </div>
</template>

<style scoped>
.login-container {
  font-family: Arial, sans-serif;
  background-color: white;
  padding: 40px;
  border-radius: 10px;
  border: 1px solid #ff9600;
  width: 350px;
  margin: 50px auto;
  text-align: center;
}
.login-container:hover {
  box-shadow: 0 4px 20px rgba(255, 150, 0, 0.2);
}

.login-title {
  font-size: 2em;
  color: #ff9600;
  font-weight: bold;
  margin-bottom: 20px;
}

input[type='text'],
input[type='password'] {
  width: 100%;
  padding: 10px;
  margin: 10px 0 20px 0;
  display: inline-block;
  border: 1px solid #ccc;
  border-radius: 5px;
  box-sizing: border-box;
}

button {
  background-color: #ff9600;
  color: white;
  padding: 10px 20px;
  border: none;
  border-radius: 5px;
  cursor: pointer;
  width: 100%;
}
button:hover {
  background-color: #e57c00;
}

.signup {
  margin-top: 20px;
  color: #888;
}
.signup a {
  color: #ff9600;
  text-decoration: none;
}
.signup a:hover {
  text-decoration: underline;
}

.error-message {
  color: red;
  margin-top: 10px;
}
</style>
