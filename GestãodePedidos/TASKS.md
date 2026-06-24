# Plano de Atividades - Gestão de Pedidos

Este plano de atividades detalha os passos para construir o sistema de Gestão de Pedidos, com base no `plan.md`.

---

## Marco 1: Fundação do Domínio e Infraestrutura

**Objetivo:** Modelar o núcleo do negócio e configurar a infraestrutura básica, incluindo banco de dados e persistência.

### 1.1: Estrutura dos Projetos
- [x] Criar a solution `OrderManagement.sln`.
- [x] Criar os projetos de Class Library: `OrderManagement.Domain`, `OrderManagement.Application`, `OrderManagement.Infrastructure`.
- [x] Criar o projeto `OrderManagement.API` (ASP.NET Core Web API).
- [x] Criar os projetos de teste: `OrderManagement.UnitTests`, `OrderManagement.IntegrationTests`, `OrderManagement.ArchTests`.
- [x] Referenciar os projetos corretamente (API -> Application -> Domain, Infrastructure -> Application).

### 1.2: Modelagem do Domínio (OrderManagement.Domain)
- [x] **Entidades:** Definir as classes `Order`, `OrderItem`, `Customer`, `Product`, e `User`.
- [x] **Agregados:** Criar o `OrderAggregate` para gerenciar as regras de negócio do pedido.
- [x] **Value Objects:** Implementar `Money`, `Address`, e `OrderStatus`.
- [x] **Eventos de Domínio:** Definir `OrderCreatedEvent`, `OrderPaidEvent`, e `OrderCancelledEvent`.
- [x] **Interfaces de Repositório:** Criar `IOrderRepository`, `ICustomerRepository`, `IProductRepository`, e `IOutboxRepository`.
- [x] **Exceções de Domínio:** Criar exceções customizadas como `OrderNotFoundException` e `InsufficientStockException`.

### 1.3: Testes Unitários do Domínio (OrderManagement.UnitTests)
- [x] Escrever testes para as regras de negócio do agregado `OrderAggregate`.
- [x] Escrever testes para as lógicas de validação das entidades e value objects.

### 1.4: Configuração da Infraestrutura (OrderManagement.Infrastructure)
- [x] Criar o arquivo `docker-compose.yml` com os serviços: `postgres`, `jaeger`, `wiremock`.
- [x] Implementar o `AppDbContext` com os `DbSet<>` para todas as entidades.
- [x] Configurar as entidades do EF Core (mapeamento de tabelas, chaves, relacionamentos).
- [x] Implementar o `AuditInterceptor` para logs de auditoria automáticos.
- [x] Gerar a primeira migração do banco com `dotnet ef migrations add InitialCreate`.
- [ ] Aplicar a migração no startup da aplicação (ou via script).
- [x] Implementar as classes de repositório: `OrderRepository`, `CustomerRepository`, `ProductRepository`, `OutboxRepository`.
- [x] Implementar os serviços de autenticação: `JwtTokenGenerator` e `RefreshTokenStore`.

---

## Marco 2: Lógica da Aplicação e API

**Objetivo:** Implementar os casos de uso do sistema (CQRS) e expô-los através de uma API web.

### 2.1: Camada de Aplicação (OrderManagement.Application)
- [ ] Configurar o MediatR no `Program.cs`.
- [ ] **Commands (Pedidos):**
    - [ ] `CreateOrderCommand` + `Handler` + `Validator`.
    - [ ] `PayOrderCommand` + `Handler` (incluindo lógica para criar `OutboxMessage`).
    - [ ] `CancelOrderCommand` + `Handler`.
- [ ] **Queries (Pedidos):**
    - [ ] `GetOrderByIdQuery` + `Handler`.
    - [ ] `ListOrdersQuery` + `Handler` (implementar paginação por cursor).
- [ ] **CRUDs (Clientes e Produtos):**
    - [ ] Implementar Commands e Queries para `Customers` e `Products`.
- [ ] **Autenticação (Auth):**
    - [ ] `LoginCommand` + `Handler` (gerar JWT e Refresh Token).
    - [ ] `RefreshTokenCommand` + `Handler` (com rotação de token).
- [ ] **Pipeline Behaviors:**
    - [ ] Criar `LoggingBehavior` para logs de request/response.
    - [ ] Criar `ValidationBehavior` para executar o FluentValidation.
    - [ ] Criar `TracingBehavior` para integração com OpenTelemetry.

### 2.2: Camada de API (OrderManagement.API)
- [ ] Configurar a autenticação JWT no `Program.cs`.
- [ ] **Controllers:**
    - [ ] Criar `OrdersController` com os endpoints definidos no `plan.md`.
    - [ ] Criar `CustomersController`, `ProductsController`, e `AuthController`.
    - [ ] Criar `AuditController` para expor os logs de auditoria.
- [ ] Proteger os endpoints com os atributos `[Authorize]` e `[Authorize(Roles = "...")]`.
- [ ] **Middlewares:**
    - [ ] Implementar `ExceptionMiddleware` para tratamento global de erros.
    - [ ] Implementar `CorrelationIdMiddleware` para rastreabilidade.
- [ ] Configurar os Health Checks (`/health`, `/health/db`).

---

## Marco 3: Resiliência, Observabilidade e Testes Avançados

**Objetivo:** Tornar a aplicação robusta, observável e garantir a qualidade com testes de integração e arquiteturais.

### 3.1: Resiliência e Confiabilidade
- [ ] **Polly:**
    - [ ] Implementar `StockService` com política de Retry (`WaitAndRetryAsync`).
    - [ ] Implementar `PaymentService` com política de Circuit Breaker.
    - [ ] Adicionar o header `Idempotency-Key` nas chamadas do `PaymentService`.
- [ ] **Outbox Pattern:**
    - [ ] Criar o `OutboxWorker` como um `BackgroundService`.
    - [ ] Implementar a lógica no worker para ler mensagens pendentes, publicá-las e marcá-las como `sent`.
- [ ] **CancellationToken:**
    - [ ] Revisar todos os fluxos assíncronos (Controllers -> Handlers -> Repositories -> Services) para garantir a propagação do `CancellationToken`.

### 3.2: Observabilidade
- [ ] Configurar o OpenTelemetry no `Program.cs` para coletar traces, métricas e logs.
- [ ] Configurar o exportador para o Jaeger.
- [ ] Adicionar Spans customizados em pontos críticos da aplicação para tracing detalhado.

### 3.3: Otimizações de Performance
- [ ] Implementar `CursorSerializer` usando `Span<T>` para evitar alocações.
- [ ] Usar `ArrayPool<T>` no `OutboxWorker` se o processamento em lote justificar.
- [ ] Usar `yield return` no `AuditController` para fazer streaming dos resultados.

### 3.4: Testes Avançados
- [ ] **Testes de Integração (OrderManagement.IntegrationTests):**
    - [ ] Configurar `Testcontainers` para subir um banco de dados PostgreSQL isolado.
    - [ ] Configurar `WireMock.Net` para mockar as APIs externas (`StockService`, `PaymentService`).
    - [ ] Escrever testes de integração para o fluxo de criação e pagamento de pedido.
- [ ] **Testes de Arquitetura (OrderManagement.ArchTests):**
    - [ ] Usar `NetArchTest.Rules` para garantir que as dependências entre camadas estão corretas (ex: Domain não pode depender da Infrastructure).
    - [ ] Adicionar regras para convenções de nomenclatura (ex: handlers devem terminar com "Handler").
