# CodeCoffe Live Platform

CodeCoffe is a low-latency, real-time live coding streaming platform built with modern architectures for high scalability and deep interactivity.

## 🏗️ Architecture Stack
- **Frontend**: Nuxt 3, Vue 3, Pinia, TailwindCSS, Video.js, WebRTC.
- **Backend**: ASP.NET Core 9, EF Core 9, MediatR, SignalR, Carter (Minimal APIs).
- **Core Dependencies**: PostgreSQL 16, Redis Stack, Nginx RTMP.
- **AI Services**: Ollama (Local), ML.NET, Semantic Kernel.

## 🚀 Getting Started

1. **Start the local infrastructure**
   ```bash
   docker-compose -f docker-compose.dev.yml up -d
   ```
   This spins up:
   - PostgreSQL 16
   - Redis Stack
   - Nginx RTMP for HLS streaming

2. **Run the Backend**
   ```bash
   cd backend
   dotnet run --project src/CodeCoffe.Api
   ```

3. **Run the Frontend**
   ```bash
   cd frontend
   npm run dev
   ```

## 📡 Streaming Output
- Push a stream (e.g. via OBS): `rtmp://localhost/live/STREAM_KEY`
- Watch HLS via Video.js: `http://localhost:8080/hls/STREAM_KEY.m3u8`

## 📁 Repository Structure
- `/backend`: Core Domain, Application logic (CQRS), APIs.
- `/frontend`: SPA Nuxt 3 project.
- `/infra`: Nginx configs and Kubernetes manifests.
- `/.github`: CI/CD Workflows.
