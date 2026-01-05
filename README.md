# 🚀 Encurtador Fullstack (.NET 9 + Angular 17)

Solução robusta para encurtamento de URLs utilizando arquitetura de microsserviços containerizados. O projeto demonstra práticas modernas de engenharia de software, incluindo cache distribuído, filas de processamento e design system responsivo.

![License](https://img.shields.io/badge/License-MIT-green)
![Status](https://img.shields.io/badge/Status-Concluído-success)
![Tests](https://img.shields.io/badge/Tests-100%25_Passed-brightgreen)
![Tech](https://img.shields.io/badge/.NET-9.0-purple)

## 🏗️ Arquitetura e Tecnologias

O sistema opera com containers orquestrados via **Docker Compose**, utilizando uma rede interna isolada para segurança.

### Backend (.NET 9)

* **Arquitetura:** Clean Architecture com Minimal APIs.
* **Banco de Dados:** PostgreSQL (Persistência) + Entity Framework Core.
* **Performance:** Redis (Cache Strategy: Write-Through) para leituras de baixa latência.
* **Segurança:** Rate Limiting nativo e validações com FluentValidation.
* **Qualidade:** Testes Unitários com xUnit e Moq.

### Frontend (Angular 17+)

* **Core:** Standalone Components, Signals e nova sintaxe de controle de fluxo (`@if`, `@for`).
* **Estilização:** SCSS modular com Design System "Glassmorphism" responsivo.
* **Integração:** HTTP Interceptors para tratamento global de erros.
* **UX:** Feedback visual (Toasts, Spinners) e persistência local (LocalStorage).

## ✨ Funcionalidades

1. **Encurtamento Inteligente:** Algoritmo de geração de códigos únicos (6 caracteres) com tratamento de colisão.
2. **Redirecionamento Rápido:** Cache no Redis evita consultas ao banco de dados em URLs populares.
3. **Analytics em Tempo Real:** Sistema de contagem de cliques (Hit Counter) persistido no PostgreSQL.
4. **Documentação Automática:** Swagger/OpenAPI integrado.
5. **Tela responsiva**: Frontend responsivo.

## 🛠️ Como Rodar (Localmente)

Pré-requisitos: Tenha o **Docker** instalado.

1. Clone o repositório:

    ```bash
    git clone https://github.com/ManoJohnsons/EncurtadorUrl.git
    cd EncurtadorUrl
    ```

2. Configure as variáveis de ambiente:

    ```bash
    # Copie o arquivo de exemplo e edite com suas credenciais
    cp .env.example .env
    
    # (Opcional) Para rodar sem Docker, configure também:
    cp EncurtadorUrl/appsettings.Development.json.example EncurtadorUrl/appsettings.Development.json
    ```

3. Suba a infraestrutura (App + Banco + Cache):

    ```bash
    docker-compose up -d --build
    ```

4. Acesse:
    * **Swagger API:** <http://localhost:7000/swagger>
    * **PgAdmin (Banco):** <http://localhost:5050>

## 🧪 Como Testar

Os testes unitários cobrem a lógica de negócio (Serviços), garantindo que o Cache e o Banco sejam chamados corretamente (Mocking).

```bash
dotnet test
```

## 📡 Endpoints Principais

* `POST /encurtar` - Recebe uma URL longa e retorna o código curto.

* `GET /{code}` - Redireciona para a URL original (registra acesso).

* `GET /stats/{code}` - Retorna JSON com o total de cliques.

## 📂 Estrutura do Projeto

```Plaintext
/
├── EncurtadorUrl/      # Backend API (.NET 9)
├── frontend/           # Frontend SPA (Angular 17)
├── docker-compose.yml  # Orquestração e Redes
└── README.md           # Documentação
```

---

Desenvolvido como projeto de portfólio aplicando conceitos de **Clean Architecture** e **DevOps**.
