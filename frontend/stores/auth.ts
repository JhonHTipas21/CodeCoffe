import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useAuthStore = defineStore('auth', () => {
    const user = ref<{ id: string; username: string; role: string } | null>(null)
    const token = ref<string | null>(null)

    const isAuthenticated = computed(() => !!token.value)
    const isStreamer = computed(() => user.value?.role === 'Streamer' || user.value?.role === 'Admin')

    function setCredentials(newToken: string, userData: any) {
        token.value = newToken
        user.value = userData
        // In a real app, you'd save token to localStorage/cookie here
    }

    function logout() {
        token.value = null
        user.value = null
    }

    return {
        user,
        token,
        isAuthenticated,
        isStreamer,
        setCredentials,
        logout
    }
})
