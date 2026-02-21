<template>
  <div class="video-container relative w-full aspect-video bg-black rounded-xl overflow-hidden shadow-2xl">
    <video
      ref="videoPlayer"
      class="video-js vjs-default-skin vjs-16-9"
      controls
      preload="auto"
      :data-setup="{}"
    >
      <source :src="streamUrl" type="application/x-mpegURL" />
    </video>
    
    <!-- CodeCoffe Custom Overlay -->
    <div class="absolute top-4 left-4 flex gap-2">
      <div class="bg-red-500 text-white text-xs font-bold px-2 py-1 rounded-sm uppercase tracking-wider animate-pulse">
        Live
      </div>
      <div class="bg-black/50 backdrop-blur-md text-white text-xs px-2 py-1 rounded-sm">
        <span class="mr-1">👁</span> {{ formatNumber(viewerCount) }}
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeUnmount } from 'vue'
import videojs from 'video.js'
import 'video.js/dist/video-js.css'
import type Player from 'video.js/dist/types/player'

const props = defineProps<{
  streamUrl: string
  viewerCount: number
}>()

const videoPlayer = ref<HTMLVideoElement | null>(null)
let player: Player | null = null

onMounted(() => {
  if (videoPlayer.value) {
    player = videojs(videoPlayer.value, {
      autoplay: true,
      controls: true,
      responsive: true,
      fluid: true,
      liveui: true,
      controlBar: {
        pictureInPictureToggle: false
      }
    }, () => {
      console.log('Video.js player is ready')
    })
  }
})

onBeforeUnmount(() => {
  if (player) {
    player.dispose()
  }
})

function formatNumber(num: number): string {
  if (num >= 1000000) return (num / 1000000).toFixed(1) + 'M'
  if (num >= 1000) return (num / 1000).toFixed(1) + 'K'
  return num.toString()
}
</script>

<style scoped>
/* Custom Video.js Theme for CodeCoffe */
:deep(.video-js) {
  @apply rounded-xl;
}
:deep(.vjs-control-bar) {
  @apply bg-black/60 backdrop-blur-md border-t border-white/10;
}
:deep(.vjs-play-progress) {
  @apply bg-primary;
}
</style>
