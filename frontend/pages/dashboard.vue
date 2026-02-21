<template>
  <NuxtLayout>
    <div class="p-6 max-w-7xl mx-auto space-y-8">
      <div>
        <h1 class="text-3xl font-bold tracking-tight">Streamer Dashboard</h1>
        <p class="text-muted-foreground mt-1">Manage your stream settings, overlays, and view analytics in real-time.</p>
      </div>

      <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
        <!-- Stream Key Panel -->
        <div class="md:col-span-2 bg-card border border-border rounded-xl p-6 shadow-sm">
          <h2 class="text-xl font-bold mb-4 flex items-center gap-2">
            <span class="text-primary">🔑</span> Stream Configuration
          </h2>
          
          <div class="space-y-4">
            <div>
              <label class="block text-sm font-medium text-muted-foreground mb-1">Server URL</label>
              <div class="flex gap-2">
                <input type="text" readonly value="rtmp://localhost/live" class="flex-1 bg-secondary border border-border rounded-md px-3 py-2 text-sm text-foreground font-mono" />
                <button class="px-3 py-2 bg-secondary hover:bg-secondary/80 rounded-md text-sm font-medium transition-colors">Copy</button>
              </div>
            </div>
            
            <div>
              <label class="block text-sm font-medium text-muted-foreground mb-1">Stream Key</label>
              <div class="flex gap-2">
                <input :type="showKey ? 'text' : 'password'" readonly value="live_123456789_abcdefg" class="flex-1 bg-secondary border border-border rounded-md px-3 py-2 text-sm text-foreground font-mono" />
                <button @click="showKey = !showKey" class="px-3 py-2 bg-secondary hover:bg-secondary/80 rounded-md text-sm font-medium transition-colors w-20 text-center">
                  {{ showKey ? 'Hide' : 'Show' }}
                </button>
                <button class="px-3 py-2 bg-secondary hover:bg-secondary/80 rounded-md text-sm font-medium transition-colors">Copy</button>
              </div>
            </div>
          </div>
        </div>

        <!-- Realtime Analytics Panel -->
        <div class="bg-card border border-border rounded-xl p-6 shadow-sm flex flex-col">
          <h2 class="text-xl font-bold mb-4 flex items-center gap-2">
            <span class="text-green-500">📊</span> Live Analytics
          </h2>
          <div class="flex-1 flex flex-col justify-center space-y-6">
            <div class="text-center">
              <div class="text-4xl font-black text-primary">{{ viewerCount }}</div>
              <div class="text-sm font-medium text-muted-foreground uppercase tracking-wider mt-1">Concurrent Viewers</div>
            </div>
            <div class="text-center">
              <div class="text-3xl font-bold text-foreground">$12.50</div>
              <div class="text-sm font-medium text-muted-foreground uppercase tracking-wider mt-1">Session Revenue</div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </NuxtLayout>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'

const showKey = ref(false)
const viewerCount = ref(1243)

onMounted(() => {
  setInterval(() => {
    viewerCount.value += Math.floor(Math.random() * 5) - 2
  }, 3000)
})
</script>
