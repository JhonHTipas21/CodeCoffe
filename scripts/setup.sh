#!/bin/bash
set -e

echo "🚀 Iniciando Setup de CodeCoffe (Entorno Development)"

# 1. Crear directorios temporales para volúmenes de Docker
echo "📁 Preparando volúmenes locales..."
mkdir -p /tmp/codecoffe/{hls,dash,clips,pgdata,redisdata}
chmod -R 777 /tmp/codecoffe

# 2. Inicializar Dapr local (si está instalado)
if command -v dapr &> /dev/null
then
    echo "🐳 Inicializando Dapr sidecars..."
    dapr init
else
    echo "⚠️ Dapr CLI no encontrado. Si deseas usar sidecars, visita https://docs.dapr.io/getting-started"
fi

# 3. Levantar Infraestructura Base
echo "⚡ Levantando Docker Compose (Postgres, Redis, Nginx-RTMP)..."
docker-compose -f docker-compose.dev.yml up -d

echo "✅ Setup Base Completado. Revisa README.md para inicializar el Backend y Frontend."
