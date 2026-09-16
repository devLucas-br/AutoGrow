# 🌱 AutoGrow

Sistema de estufa inteligente baseado em IoT. O projeto integra um microcontrolador ESP32, sensoriamento ambiental e uma Web API em .NET para coleta, armazenamento e análise estatística de dados de temperatura e umidade.

## 📋 Visão geral

O AutoGrow nasceu como um exercício progressivo de aprendizado — sensor → Wi-Fi → HTTP/JSON — e evoluiu para uma plataforma completa de monitoramento, com backend na nuvem e planos de expansão para controle ativo e análise de capacidade de processo (Cp/Cpk).

**Fluxo atual de dados:**

```
ESP32 + DHT22  →  HTTP POST (JSON)  →  API .NET (Render)  →  PostgreSQL (Neon)
      ↓
  Display OLED (leitura local)
```

## 🔧 Hardware

- **ESP32** — microcontrolador principal
- **DHT22** — sensor de temperatura e umidade (GPIO 4)
- **Display OLED SSD1306 0.96"** — exibição local das leituras (I2C: SDA → GPIO 21, SCL → GPIO 22)

## 💻 Stack de software

**Firmware (ESP32 / Arduino)**
- Bibliotecas: DHT sensor library, ArduinoJson, Adafruit SSD1306, Adafruit GFX
- Conexão HTTPS via `WiFiClientSecure` (com tratamento de cold start do Render)

**Backend**
- .NET 9 / ASP.NET Core (Web API)
- Entity Framework Core com provedor Npgsql
- TimeZoneConverter (conversão UTC → horário de Brasília)

**Banco de dados**
- PostgreSQL hospedado no Neon (free tier)

**Infraestrutura**
- Deploy via Docker no Render (free tier)
- Controle de versão com Git/GitHub

## 📁 Organização do firmware

O firmware é dividido em sketches numerados, cada um representando uma etapa de aprendizado e integração:

| Sketch | Descrição |
|---|---|
| `01-sensor-dht` | Leitura básica do DHT22 e geração do JSON |
| `02-wifi-conexao` | Conexão e monitoramento de status Wi-Fi |
| `03-api-conexao` | Envio das leituras via HTTP POST para a API |
| `04-deploy-render` | Ajustes para consumir a API já publicada no Render (HTTPS) |
| `05-display-oled` | Integração do display OLED com as leituras |

Arquivos de configuração sensíveis (`config.h`, `configIP.h`) não são versionados — use os templates `.h.example` como base.

## 📡 API

**Endpoints atuais:**
- `POST /api/Sensor` — recebe uma leitura no formato `{"nome":"DHT22","temp":X.X,"umid":X.X}` e persiste no banco
- `GET /api/Sensor` — retorna as últimas 50 leituras registradas

## ✅ Funcionalidades já implementadas

- Leitura de temperatura e umidade via DHT22
- Envio de dados via HTTP/JSON do ESP32 para a API
- Persistência em banco de dados na nuvem (PostgreSQL/Neon)
- API REST em .NET publicada em produção (Render/Docker)
- Exibição local das leituras em display OLED
- Timestamps armazenados em UTC, convertidos para horário local na camada de resposta

## 🚧 Em desenvolvimento — Análise estatística (VPD + Cp/Cpk)

A próxima etapa do projeto é a implementação de indicadores de capacidade de processo, permitindo avaliar estatisticamente se as condições ambientais da estufa estão dentro de limites aceitáveis para cada fase de cultivo.

- **VPD (Déficit de Pressão de Vapor)**: cálculo automático a partir de temperatura e umidade, armazenado junto a cada leitura
- **Fases de cultivo (`PlantPhase`)**: cada fase define limites inferior e superior (LSL/USL) de VPD, com data de ativação
- **Cp/Cpk**: cálculo dos índices de capacidade de processo em janelas contíguas — cada período de análise começa exatamente onde o anterior terminou, garantindo rastreabilidade histórica sem sobreposições ou lacunas (decisão tomada visando defensibilidade acadêmica no TCC)
- **Disparo automático**: o cálculo de Cp/Cpk é executado de forma oportunista a cada requisição recebida do ESP32, verificando se já se passaram 24 horas desde o último cálculo

## ⚙️ Configuração local

1. Copie os templates de configuração e preencha com seus dados:
   ```
   cp config.h.example config.h
   cp configIP.h.example configIP.h
   ```
2. Para testes locais, use o IP da máquina na rede local (não `127.0.0.1`) em `SERVER_URL`, dentro de `configIP.h`.
3. Configure a string de conexão do PostgreSQL via User Secrets (local) ou variáveis de ambiente (produção).
