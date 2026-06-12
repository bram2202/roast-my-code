# 🔥 Roast My Code

A local app that lets you paste code and have an AI roast it, then give you a serious code review with inline suggestions.

Built with **.NET 10 Web API** and **Angular 19**, powered by a local **Ollama** instance.

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/)
- Angular CLI: `npm install -g @angular/cli`
- [Ollama](https://ollama.com/) running on your local network with the `llama3.2` model pulled:
  ```bash
  ollama pull llama3.1:8b
  ```

---

## Configuration

Ollama settings live in [`Backend/RoastMyCode.Api/appsettings.json`](Backend/RoastMyCode.Api/appsettings.json):

```json
"Ollama": {
  "BaseUrl": "http://<ollama_server>:11434",
  "Model": "llama3.1:8b",
  "TimeoutSeconds": 120
}
```

Change `BaseUrl` to match your Mac Mini's IP/hostname. No recompile needed.

---

## Running the app

### 1. Start the backend

```bash
cd Backend
dotnet run --project RoastMyCode.Api
```

API listens on **http://localhost:5013**.

### 2. Start the frontend

```bash
cd Frontend
ng serve
```

Open **http://localhost:4200** in your browser.

The Angular dev server proxies all `/api` requests to `http://localhost:5013` automatically.

---

## Project structure

```
roast-my-code/
├── Backend/
│   └── RoastMyCode.Api/
│       ├── Controllers/      POST /api/roast
│       ├── Services/         RoastService + OllamaClient
│       ├── Models/           Request/response models
│       └── Configuration/    OllamaSettings (bound from appsettings.json)
└── Frontend/
    └── src/app/
        ├── components/       CodeEditorComponent, RoastResultComponent
        ├── services/         RoastService (HTTP calls)
        └── models/           RoastRequest, RoastResponse
```
