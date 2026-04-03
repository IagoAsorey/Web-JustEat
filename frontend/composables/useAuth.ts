import { ref } from 'vue'

const isAuthenticated = ref(false)
const username = ref('')

const login = (user: string) => {
  isAuthenticated.value = true
  username.value = user
  localStorage.setItem('isAuthenticated', 'true')
  localStorage.setItem('username', user)
}

const logout = () => {
  isAuthenticated.value = false
  username.value = ''
  localStorage.removeItem('isAuthenticated')
  localStorage.removeItem('username')
}

const loadAuthState = () => {
  isAuthenticated.value = localStorage.getItem('isAuthenticated') === 'true'
  username.value = localStorage.getItem('username') || ''
}

export function useAuth() {
  return {
    isAuthenticated,
    username,
    login,
    logout,
    loadAuthState,
  }
}
