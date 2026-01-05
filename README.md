# 🔗 Encurtador de URL High-Performance (.NET 9)

Um serviço robusto de encurtamento de URLs construído com foco em performance, escalabilidade e boas práticas de Engenharia de Software.

![Status](https://img.shields.io/badge/Status-Concluído-success)
![Tests](https://img.shields.io/badge/Tests-100%25_Passed-brightgreen)
![Tech](https://img.shields.io/badge/.NET-9.0-purple)

## 🚀 Tecnologias e Arquitetura

O projeto utiliza uma arquitetura híbrida para garantir baixa latência em leituras e consistência em escritas.

* **Core:** .NET 9 (Minimal APIs)
* **Cache:** Redis (Estratégia Write-Through para leituras em <5ms)
* **Banco de Dados:** PostgreSQL (Persistência relacional e Logs)
* **ORM:** Entity Framework Core (Code-First)
* **Containerização:** Docker & Docker Compose
* **Testes:** xUnit + Moq
* **Design Patterns:** Repository Pattern, Dependency Injection, SOLID.

## ✨ Funcionalidades

1. **Encurtamento Inteligente:** Algoritmo de geração de códigos únicos (6 caracteres) com tratamento de colisão.
2. **Redirecionamento Rápido:** Cache no Redis evita consultas ao banco de dados em URLs populares.
3. **Analytics em Tempo Real:** Sistema de contagem de cliques (Hit Counter) persistido no PostgreSQL.
4. **Documentação Automática:** Swagger/OpenAPI integrado.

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

---

Desenvolvido como projeto de portfólio aplicando conceitos de **Clean Architecture** e **DevOps**.
