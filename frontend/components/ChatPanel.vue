<template>
  <div class="flex flex-col h-full bg-card border-l border-border">
    <div class="p-4 border-b border-border font-bold text-sm tracking-wide flex justify-between items-center">
      <span>Stream Chat</span>
      <span class="text-xs text-muted-foreground">WebRTC P2P</span>
    </div>
    
    <div ref="chatContainer" class="flex-1 overflow-y-auto p-4 space-y-3">
      <div v-for="msg in messages" :key="msg.id" class="text-sm">
        <span class="font-bold text-primary mr-2">{{ msg.username }}:</span>
        <span class="text-foreground/90 break-words">{{ msg.text }}</span>
      </div>
    </div>
    
    <div class="p-4 border-t border-border">
      <form @submit.prevent="sendMessage" class="flex gap-2">
        <input 
          v-model="newMessage" 
          type="text" 
          placeholder="Send a message..." 
          class="flex-1 bg-secondary text-foreground text-sm rounded-md px-3 py-2 focus:outline-none focus:ring-1 focus:ring-primary"
        />
        <button 
          type="submit"
          class="bg-primary text-primary-foreground px-4 py-2 rounded-md text-sm font-medium hover:opacity-90 transition-opacity disabled:opacity-50"
          :disabled="!newMessage.trim()"
        >
          Chat
        </button>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch, nextTick } from 'vue'

const props = defineProps<{
  channelId: string
}>()

interface ChatMessage {
  id: string
  username: string
  text: string
  timestamp: Date
}

const newMessage = ref('')
const messages = ref<ChatMessage[]>([
  { id: '1', username: 'System', text: 'Welcome to CodeCoffe Chat!', timestamp: new Date() }
])
const chatContainer = ref<HTMLElement | null>(null)

// Pseudo WebRTC/SignalR integration
function sendMessage() {
  if (!newMessage.value.trim()) return
  
  messages.value.push({
    id: Date.now().toString(),
    username: 'GuestUser', // Ideally from Pinia auth store
    text: newMessage.value,
    timestamp: new Date()
  })
  
  newMessage.value = ''
  
  // Auto-scroll logic
  nextTick(() => {
    if (chatContainer.value) {
      chatContainer.value.scrollTop = chatContainer.value.scrollHeight
    }
  })
}
</script>
