# Bilhete da Sorte — Gerador de Jogos da Lotofácil

Um gerador de combinações aleatórias de **Lotofácil** (15 números de 1 a 25),
construído em **C# / ASP.NET Core (Minimal API)** com frontend estático
em HTML/CSS/JS puro, num visual de "bilhete de papel térmico".

> Este projeto apenas gera combinações aleatórias para conferência/estudo.
> Não tem qualquer vínculo com a Caixa Econômica Federal e não realiza apostas reais.

## Requisitos

- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)

## Como rodar

```bash
cd LotteryGenerator
dotnet run
```

Depois abra o endereço mostrado no terminal (algo como
`http://localhost:5000` ou `https://localhost:5001`) no navegador.

## Estrutura

```
LotteryGenerator/
├── Program.cs                 # Minimal API + arquivos estáticos
├── Models/LotteryGame.cs      # Regras de cada jogo (faixa de números, quantidade)
├── Services/LotteryService.cs # Sorteio aleatório criptográfico (Fisher-Yates)
└── wwwroot/
    ├── index.html             # Página do "bilhete"
    ├── css/style.css          # Visual de papel térmico com carimbo
    └── js/app.js              # Consome a API e anima os números
```

## Endpoints da API

- `GET /api/jogos` — lista os jogos disponíveis e suas regras (apenas Lotofácil).
- `GET /api/gerar?tipo=lotofacil` — gera uma nova combinação de 15 números da Lotofácil.

## Publicar / distribuir

Para gerar um build de produção:

```bash
dotnet publish -c Release -o ./publish
```

O conteúdo de `./publish` pode ser hospedado em qualquer servidor com
suporte a ASP.NET Core (Azure App Service, IIS, Docker, etc.).

## Publicar online de graça

O projeto já inclui um `Dockerfile`, que é a forma mais simples de subir
em serviços com camada gratuita. Recomendado: **Render.com**.

1. Crie um repositório no GitHub e suba esta pasta (`LotteryGenerator/`) nele.
2. Crie uma conta grátis em https://render.com.
3. Clique em **New +** → **Web Service** → conecte seu repositório GitHub.
4. Em "Environment", escolha **Docker** (o Render detecta o `Dockerfile` sozinho).
5. Plano: **Free**. Clique em **Create Web Service**.
6. Aguarde o build (uns 2–3 minutos) — o Render te dá uma URL pública tipo
   `https://bilhete-da-sorte.onrender.com`.

Alternativas gratuitas equivalentes, também via Docker:
- **Fly.io** (`fly launch` detecta o Dockerfile automaticamente).
- **Railway.app** (free trial em créditos, depois pago).
- **Azure App Service** (camada F1 grátis, mas exige conta Azure e é um pouco mais burocrático).

> No plano gratuito do Render o site "dorme" após alguns minutos sem uso
> e demora ~30s para acordar na primeira visita — normal e sem custo.
