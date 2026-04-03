<script setup lang="ts">
import { ref } from 'vue'

const username = ref('')
const email = ref('')
const password = ref('')
const confirmPassword = ref('')
const successMessage = ref('')
const errorMessage = ref('')

const router = useRouter()
const { login } = useAuth()
const { apiFetch } = useApi()

const handleRegister = async () => {
  if (password.value !== confirmPassword.value) {
    errorMessage.value = 'Passwords do not match!'
    return
  }

  try {
    const response = await apiFetch('/User_Register', {
      method: 'POST',
      body: JSON.stringify({
        user: {
          username: username.value,
          email: email.value,
          password: password.value,
        },
      }),
    })

    if (!response.ok) {
      const errorData = await response.json().catch(() => ({}))
      errorMessage.value =
        typeof errorData.message === 'string' ? errorData.message : 'Registration failed'
      return
    }

    const successData = await response.json()
    successMessage.value =
      typeof successData.message === 'string'
        ? successData.message
        : 'User registered successfully!'
    login(username.value)
    await router.push('/')
    window.location.reload()
  } catch (err) {
    errorMessage.value = err instanceof Error ? err.message : 'Registration failed'
  }
}
</script>

<template>
  <div class="register-container">
    <h2 class="register-title">Register</h2>

    <form @submit.prevent="handleRegister">
      <input id="username" v-model="username" type="text" placeholder="Username" required>
      <input id="email" v-model="email" type="email" placeholder="Email" required>
      <input id="password" v-model="password" type="password" placeholder="Password" required>
      <input
        id="confirm-password"
        v-model="confirmPassword"
        type="password"
        placeholder="Confirm Password"
        required
      >
      <button type="submit">Register</button>
    </form>

    <p v-if="errorMessage" class="error-message">{{ errorMessage }}</p>
    <p v-if="successMessage" class="success-message">{{ successMessage }}</p>

    <p class="login">
      Already have an account?
      <NuxtLink to="/accounts/login">Login here</NuxtLink>
    </p>
  </div>
</template>

<style scoped>
.register-container {
  font-family: Arial, sans-serif;
  background-color: white;
  padding: 30px;
  border-radius: 10px;
  border: 1px solid #ff9600;
  width: 350px;
  margin: 50px auto;
  text-align: center;
}
.register-container:hover {
  box-shadow: 0 4px 20px rgba(255, 150, 0, 0.2);
}

.register-title {
  font-size: 2em;
  color: #ff9600;
  font-weight: bold;
  margin-bottom: 20px;
}

input[type='text'],
input[type='email'],
input[type='password'] {
  width: 100%;
  padding: 10px;
  margin: 10px 0 15px 0;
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

.login {
  margin-top: 15px;
  color: #888;
}
.login a {
  color: #ff9600;
  text-decoration: none;
}
.login a:hover {
  text-decoration: underline;
}

.error-message {
  color: red;
  margin-top: 8px;
}
.success-message {
  color: green;
  margin-top: 8px;
}
</style>
