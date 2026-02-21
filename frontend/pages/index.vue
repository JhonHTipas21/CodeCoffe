<template>
  <NuxtLayout>
    <div class="h-[calc(100vh-3.5rem)] flex flex-col lg:flex-row">
      <!-- Player Section -->
      <div class="flex-1 min-w-0 p-4 lg:p-6 overflow-y-auto">
        <StreamPlayer 
          :stream-url="streamUrl" 
          :viewer-count="viewerCount" 
        />
        
        <div class="mt-6 flex justify-between items-start border-b border-border pb-6">
          <div class="space-y-2">
            <h1 class="text-2xl font-bold tracking-tight">Building a SaaS from scratch (Day 4)</h1>
            <div class="flex items-center gap-4 text-sm">
              <span class="text-primary font-medium hover:underline cursor-pointer">DevStreamer_1</span>
              <span class="text-muted-foreground px-2 py-0.5 rounded-full bg-secondary">Vue.js</span>
              <span class="text-muted-foreground px-2 py-0.5 rounded-full bg-secondary">C#</span>
            </div>
          </div>
          <div class="flex items-center gap-3">
            <button class="bg-primary hover:bg-primary/90 text-primary-foreground px-4 py-2 rounded-md font-medium text-sm transition-colors flex items-center gap-2">
              <span class="text-lg">💖</span> Follow
            </button>
            <button class="bg-secondary hover:bg-secondary/80 text-secondary-foreground px-4 py-2 rounded-md font-medium text-sm transition-colors flex items-center gap-2">
              <span class="text-lg">💎</span> Subscribe
            </button>
          </div>
        </div>
        
        <!-- Streamer Details / Panels -->
        <div class="mt-6 p-4 rounded-xl bg-card border border-border">
          <h2 class="font-bold text-lg mb-2 border-b border-border pb-2">About DevStreamer_1</h2>
          <p class="text-sm text-foreground/80">Senior Fullstack Engineer. Currently building an open-source productivity app live. Ask questions in the chat!</p>
        </div>
      </div>

      <!-- Chat Sidebar -->
      <aside class="w-full lg:w-[350px] lg:border-l lg:border-border h-[400px] lg:h-full flex-shrink-0">
        <ChatPanel channel-id="channel_devstreamer_1" />
      </aside>
    </div>
  </NuxtLayout>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'

// Pseudo stream URL matching the Nginx RTMP configuration
const streamUrl = ref('http://localhost:8080/hls/test_stream.m3u8')
const viewerCount = ref(1243)

onMounted(() => {
  // Simulate viewer fluctuation
  setInterval(() => {
    viewerCount.value += Math.floor(Math.random() * 5) - 2
  }, 5000)
})
</script>
