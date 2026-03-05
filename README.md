# StudyBuddy — Educational AI Assistant API

> .NET 8 · Clean Architecture · EF Core · PostgreSQL · Semantic Kernel · OpenAI

---

## Quick Start (Docker)

```bash
# 1. Copy env file and add your OpenAI key
cp .env.example .env
# edit .env → OPENAI_API_KEY=sk-...

# 2. Start everything
docker-compose up --build

# Swagger UI  →  http://localhost:8080
# Health      →  http://localhost:8080/health
```

---

## Local Development

### Prerequisites
- .NET 8 SDK
- PostgreSQL 16+

### Setup
```bash
# 1. Create DB
psql -U postgres -c "CREATE USER studybuddy WITH PASSWORD 'studybuddy_password';"
psql -U postgres -c "CREATE DATABASE studybuddy_dev OWNER studybuddy;"

# 2. Set your API key in appsettings.Development.json

# 3. Install EF CLI (once)
dotnet tool install --global dotnet-ef

# 4. Create & apply migrations
dotnet ef migrations add InitialCreate \
  --project src/StudyBuddy.Infrastructure \
  --startup-project src/StudyBuddy.API \
  --output-dir Data/Migrations

dotnet ef database update \
  --project src/StudyBuddy.Infrastructure \
  --startup-project src/StudyBuddy.API

# 5. Run
cd src/StudyBuddy.API && dotnet run
```

---

## API — cURL Examples

### 1. Upload a lecture
```bash
curl -s -X POST http://localhost:8080/api/v1/lectures \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Introduction to Photosynthesis",
    "description": "Biology 101 — Chapter 3",
    "content": "Photosynthesis is the process by which plants convert sunlight into chemical energy. Using carbon dioxide and water, plants produce glucose and oxygen via the equation: 6CO2 + 6H2O + light → C6H12O6 + 6O2. The process occurs in chloroplasts and has two stages: the light-dependent reactions (thylakoid membrane), which produce ATP and NADPH, and the Calvin cycle (stroma), which uses those products to fix CO2 into glucose. Chlorophyll, the green pigment, is responsible for capturing light energy."
  }' | python3 -m json.tool
```
Save the returned `id` as `LECTURE_ID`.

### 2. Generate a summary
```bash
curl -s -X POST http://localhost:8080/api/v1/lectures/$LECTURE_ID/summaries/generate \
  | python3 -m json.tool
```

### 3. Generate a quiz
```bash
curl -s -X POST http://localhost:8080/api/v1/lectures/$LECTURE_ID/quizzes/generate \
  | python3 -m json.tool
```

### 4. Chat with the lecture (new session)
```bash
curl -s -X POST http://localhost:8080/api/v1/lectures/$LECTURE_ID/chat \
  -H "Content-Type: application/json" \
  -d '{"question": "What are the two main stages of photosynthesis?"}' \
  | python3 -m json.tool
```
Save the returned `sessionId`.

### 5. Continue the chat session
```bash
curl -s -X POST http://localhost:8080/api/v1/lectures/$LECTURE_ID/chat \
  -H "Content-Type: application/json" \
  -d "{\"question\": \"Where exactly do the light reactions happen?\", \"sessionId\": \"$SESSION_ID\"}" \
  | python3 -m json.tool
```

### 6. Get session history
```bash
curl -s http://localhost:8080/api/v1/lectures/$LECTURE_ID/chat/sessions/$SESSION_ID \
  | python3 -m json.tool
```

### 7. List all lectures
```bash
curl -s "http://localhost:8080/api/v1/lectures?page=1&pageSize=10" | python3 -m json.tool
```

---

## Project Structure

```
StudyBuddy/
├── src/
│   ├── StudyBuddy.Domain/               # Entities, enums — no dependencies
│   ├── StudyBuddy.Application/          # Interfaces, Services, DTOs
│   ├── StudyBuddy.Infrastructure/       # EF Core, Repositories, AI (SemanticKernel)
│   └── StudyBuddy.API/                  # Controllers, Middleware, Program.cs
├── docker/postgres/init.sql
├── Dockerfile
├── docker-compose.yml
└── StudyBuddy.sln
```

## Configuration

| Key | Default | Notes |
|-----|---------|-------|
| `OpenAI:ApiKey` | — | **Required** |
| `OpenAI:ModelId` | `gpt-4.1-mini` | |
| `OpenAI:Temperature` | `0.3` | 0.0–1.0 |
| `OpenAI:MaxSummaryTokens` | `1000` | |
| `OpenAI:MaxQuizTokens` | `2000` | |
| `OpenAI:MaxChatTokens` | `800` | |
