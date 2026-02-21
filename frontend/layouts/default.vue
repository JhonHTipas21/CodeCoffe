<template>
  <div class="min-h-screen bg-background text-foreground flex flex-col">
    <header class="h-14 border-b border-border bg-card/50 backdrop-blur-sm sticky top-0 z-50 flex items-center px-6 justify-between">
      <div class="flex items-center gap-2">
        <div class="w-8 h-8 rounded-lg bg-primary flex items-center justify-center font-bold text-primary-foreground">
          C
        </div>
        <span class="font-bold text-lg tracking-tight">CodeCoffe</span>
      </div>
      <nav class="flex gap-6 text-sm font-medium text-muted-foreground">
        <NuxtLink to="/" class="hover:text-foreground transition-colors">Browse</NuxtLink>
        <NuxtLink to="/dashboard" class="hover:text-foreground transition-colors">Streamer Dashboard</NuxtLink>
      </nav>
      <div class="flex items-center gap-4">
        <button class="text-sm font-medium hover:text-primary transition-colors">Log In</button>
        <button class="text-sm font-medium bg-primary text-primary-foreground px-4 py-1.5 rounded-full hover:opacity-90 transition-opacity">
          Sign Up
        </button>
      </div>
    </header>

    <main class="flex-1 flex overflow-hidden">
      <!-- Sidebar Navigation Placeholder -->
      <aside class="w-64 border-r border-border hidden lg:block bg-card/30 p-4">
        <h3 class="text-xs font-bold uppercase tracking-wider text-muted-foreground mb-4">Recommended Channels</h3>
        <!-- Channel Iteration -->
        <div class="space-y-3">
          <div v-for="i in 5" :key="i" class="flex items-center gap-3 cursor-pointer hover:bg-secondary/50 p-2 rounded-md transition-colors">
            <div class="w-8 h-8 rounded-full bg-secondary"></div>
            <div class="flex-1 overflow-hidden">
              <div class="text-sm font-bold truncate">DevStreamer_{{i}}</div>
              <div class="text-xs text-muted-foreground truncate">Building a SaaS from scratch</div>
            </div>
            <div class="text-xs font-medium text-red-500 flex items-center gap-1">
              <div class="w-1.5 h-1.5 rounded-full bg-red-500"></div>
              1.{{i}}k
            </div>
          </div>
        </div>
      </aside>

      <!-- Main Content Area -->
      <div class="flex-1 overflow-y-auto w-full">
        <slot />
      </div>
    </main>
  </div>
</template>
