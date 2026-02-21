# CodeCoffe Architecture

```mermaid
graph TD
    %% Users
    Viewer[Viewer / User]
    Streamer[Streamer]

    %% Ingress & Edge
    subgraph Edge
        LB[Load Balancer / NGINX]
        RTMP[Nginx RTMP Module]
    end

    %% Frontend App
    subgraph Frontend Stack
        Nuxt[Nuxt 3 SSR App]
        Pinia[Pinia Store]
        VideoJS[Video.js Player]
        WebRTC[WebRTC Mockup]
    end

    %% Backend Services
    subgraph Backend Core .NET 9
        API[Minimal API / Carter]
        CQRS[Application CQRS / MediatR]
        Domain[Domain Entities]
        SignalR[SignalR ChatHub]
    end

    %% AI Services
    subgraph AI Engine
        ML[ML.NET Hype Detector]
        FFmpeg[FFmpeg Clip Generator]
    end

    %% Infrastructure & Persistance
    subgraph Infrastructure
        PG[(PostgreSQL 16)]
        Redis[(Redis Stack)]
        Dapr[Dapr Sidecars]
    end

    %% Connections
    Streamer -- "OBS / Stream (RTMP)" --> RTMP
    Viewer -- "HTTPS" --> LB
    Viewer -- "HLS" --> VideoJS

    LB -- "Routes" --> Nuxt
    LB -- "API Calls" --> API
    LB -- "WebSockets" --> SignalR

    Nuxt -- "State" --> Pinia
    Nuxt -- "P2P WebRTC Fallback" --> WebRTC

    API -- "Commands/Queries" --> CQRS
    CQRS -- "Business Logic" --> Domain
    CQRS -- "EF Core" --> PG
    CQRS -- "Cache/PubSub" --> Redis
    SignalR -- "Backplane" --> Redis

    API -- "Triggers" --> ML
    ML -- "Detects Hype > 0.85" --> FFmpeg
    FFmpeg -- "Reads video chunks" --> RTMP
    FFmpeg -- "Creates mp4" --> API

    Dapr -. "Sidecar Management" .-> Redis
```

## Key Components:

1.  **Nuxt 3 Frontend**: Serves the UI, handles state with Pinia, and streams HLS content using Video.js.
2.  **Nginx RTMP**: Acts as the ingest server for streamers using OBS, converting RTMP to HLS chunks for viewers.
3.  **.NET 9 Backend**: Handles authentication, chat (SignalR), and business logic using Clean Architecture and CQRS.
4.  **AI Engine**: Monitors chat velocity and keywords using ML.NET to detect "hype" moments, triggering FFmpeg to generate automated clips.
5.  **Data Layer**: PostgreSQL for persistent relational data (users, configurations) and Redis for caching, Pub/Sub, and SignalR backplane.
