# OrderManagement — Plano do Projeto

## Ideia do Projeto

Sistema de Gestão de Pedidos com foco em estudo de conceitos .NET sênior.

**Fluxo principal:**
1. Cliente faz um pedido
2. Pedido é processado
3. Estoque é verificado (com retry via Polly)
4. Pagamento é chamado (com circuit breaker via Polly)
5. Pedido confirmado ou cancelado
6. Evento gravado via Outbox Pattern e despachado de forma confiável
7. Tudo rastreado via OpenTelemetry

---

## Estrutura de Pastas

```
OrderManagement/
│
├── docker-compose.yml                        ← PostgreSQL + Jaeger + WireMock
├── docker-compose.override.yml               ← overrides de dev local
│
├── src/
│   ├── OrderManagement.Domain/
│   │   ├── Entities/
│   │   │   ├── Order.cs
│   │   │   ├── OrderItem.cs
│   │   │   ├── Customer.cs
│   │   │   ├── Product.cs
│   │   │   └── User.cs                       ← entidade para autenticação JWT
│   │   ├── ValueObjects/
│   │   │   ├── Money.cs
│   │   │   ├── Address.cs
│   │   │   └── OrderStatus.cs
│   │   ├── Aggregates/
│   │   │   └── OrderAggregate.cs
│   │   ├── Events/
│   │   │   ├── OrderCreatedEvent.cs
│   │   │   ├── OrderPaidEvent.cs
│   │   │   └── OrderCancelledEvent.cs
│   │   ├── Repositories/
│   │   │   ├── IOrderRepository.cs
│   │   │   ├── ICustomerRepository.cs
│   │   │   ├── IProductRepository.cs
│   │   │   └── IOutboxRepository.cs          ← repositório do Outbox
│   │   └── Exceptions/
│   │       ├── OrderNotFoundException.cs
│   │       ├── InsufficientStockException.cs
│   │       ├── CustomerNotFoundException.cs
│   │       └── ProductNotFoundException.cs
│   │
│   ├── OrderManagement.Application/
│   │   ├── Orders/
│   │   │   ├── Commands/
│   │   │   │   ├── CreateOrder/
│   │   │   │   │   ├── CreateOrderCommand.cs
│   │   │   │   │   ├── CreateOrderHandler.cs
│   │   │   │   │   └── CreateOrderValidator.cs
│   │   │   │   ├── CancelOrder/
│   │   │   │   │   ├── CancelOrderCommand.cs
│   │   │   │   │   └── CancelOrderHandler.cs
│   │   │   │   └── PayOrder/
│   │   │   │       ├── PayOrderCommand.cs
│   │   │   │       └── PayOrderHandler.cs    ← grava Outbox + idempotency key
│   │   │   └── Queries/
│   │   │       ├── GetOrderById/
│   │   │       │   ├── GetOrderByIdQuery.cs
│   │   │       │   └── GetOrderByIdHandler.cs
│   │   │       └── ListOrders/
│   │   │           ├── ListOrdersQuery.cs    ← cursor-based pagination
│   │   │           └── ListOrdersHandler.cs
│   │   ├── Customers/
│   │   │   ├── Commands/
│   │   │   │   ├── CreateCustomer/
│   │   │   │   │   ├── CreateCustomerCommand.cs
│   │   │   │   │   ├── CreateCustomerHandler.cs
│   │   │   │   │   └── CreateCustomerValidator.cs
│   │   │   │   └── UpdateCustomer/
│   │   │   │       ├── UpdateCustomerCommand.cs
│   │   │   │       ├── UpdateCustomerHandler.cs
│   │   │   │       └── UpdateCustomerValidator.cs
│   │   │   └── Queries/
│   │   │       ├── GetCustomerById/
│   │   │       │   ├── GetCustomerByIdQuery.cs
│   │   │       │   └── GetCustomerByIdHandler.cs
│   │   │       └── ListCustomers/
│   │   │           ├── ListCustomersQuery.cs
│   │   │           └── ListCustomersHandler.cs
│   │   ├── Products/
│   │   │   ├── Commands/
│   │   │   │   ├── CreateProduct/
│   │   │   │   │   ├── CreateProductCommand.cs
│   │   │   │   │   ├── CreateProductHandler.cs
│   │   │   │   │   └── CreateProductValidator.cs
│   │   │   │   └── UpdateStock/
│   │   │   │       ├── UpdateStockCommand.cs
│   │   │   │       ├── UpdateStockHandler.cs
│   │   │   │       └── UpdateStockValidator.cs
│   │   │   └── Queries/
│   │   │       ├── GetProductById/
│   │   │       │   ├── GetProductByIdQuery.cs
│   │   │       │   └── GetProductByIdHandler.cs
│   │   │       └── ListProducts/
│   │   │           ├── ListProductsQuery.cs
│   │   │           └── ListProductsHandler.cs
│   │   ├── Auth/
│   │   │   ├── Commands/
│   │   │   │   ├── Login/
│   │   │   │   │   ├── LoginCommand.cs
│   │   │   │   │   ├── LoginHandler.cs       ← gera JWT + refresh token
│   │   │   │   │   └── LoginValidator.cs
│   │   │   │   └── RefreshToken/
│   │   │   │       ├── RefreshTokenCommand.cs
│   │   │   │       └── RefreshTokenHandler.cs ← rotação de refresh token
│   │   ├── Behaviors/
│   │   │   ├── LoggingBehavior.cs
│   │   │   ├── ValidationBehavior.cs
│   │   │   └── TracingBehavior.cs
│   │   └── EventHandlers/
│   │       ├── OrderCreatedEventHandler.cs
│   │       └── OrderPaidEventHandler.cs
│   │
│   ├── OrderManagement.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── Interceptors/
│   │   │   │   └── AuditInterceptor.cs       ← SaveChangesInterceptor p/ audit_logs
│   │   │   ├── Migrations/
│   │   │   └── Repositories/
│   │   │       ├── OrderRepository.cs
│   │   │       ├── CustomerRepository.cs
│   │   │       ├── ProductRepository.cs
│   │   │       └── OutboxRepository.cs       ← persiste mensagens do Outbox
│   │   ├── ExternalServices/
│   │   │   ├── PaymentService.cs             ← circuit breaker + idempotency key
│   │   │   └── StockService.cs               ← retry via Polly
│   │   ├── Outbox/
│   │   │   └── OutboxWorker.cs               ← BackgroundService que publica eventos
│   │   ├── Auth/
│   │   │   ├── JwtTokenGenerator.cs          ← geração e assinatura do JWT
│   │   │   └── RefreshTokenStore.cs          ← armazena refresh tokens no banco
│   │   └── Telemetry/
│   │       └── TelemetryConfiguration.cs
│   │
│   └── OrderManagement.API/
│       ├── Controllers/
│       │   ├── OrdersController.cs
│       │   ├── CustomersController.cs
│       │   ├── ProductsController.cs
│       │   ├── AuditController.cs
│       │   └── AuthController.cs             ← login + refresh
│       ├── Middlewares/
│       │   ├── ExceptionMiddleware.cs
│       │   └── CorrelationIdMiddleware.cs
│       └── Program.cs
│
└── tests/
    ├── OrderManagement.UnitTests/             ← Domain puro, sem I/O
    ├── OrderManagement.IntegrationTests/      ← Testcontainers + WireMock.Net
    └── OrderManagement.ArchTests/             ← NetArchTest.Rules
```

---

## Tabelas PostgreSQL

```sql
CREATE TABLE customers (
    id          UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name        VARCHAR(100) NOT NULL,
    email       VARCHAR(150) NOT NULL UNIQUE,
    street      VARCHAR(200),
    city        VARCHAR(100),
    zip_code    VARCHAR(20),
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE users (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    email           VARCHAR(150) NOT NULL UNIQUE,
    password_hash   TEXT NOT NULL,
    role            VARCHAR(50) NOT NULL DEFAULT 'customer',
    refresh_token   TEXT,
    refresh_token_expires_at TIMESTAMPTZ,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE products (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name            VARCHAR(200) NOT NULL,
    description     TEXT,
    price           NUMERIC(10,2) NOT NULL,
    stock_quantity  INT NOT NULL DEFAULT 0,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ
);

CREATE TABLE orders (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    customer_id     UUID NOT NULL REFERENCES customers(id),
    status          VARCHAR(30) NOT NULL,
    total_amount    NUMERIC(10,2) NOT NULL,
    currency        VARCHAR(3) NOT NULL DEFAULT 'BRL',
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ
);

CREATE TABLE order_items (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    order_id     UUID NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id   UUID NOT NULL REFERENCES products(id),
    product_name VARCHAR(200) NOT NULL,
    quantity     INT NOT NULL CHECK (quantity > 0),
    unit_price   NUMERIC(10,2) NOT NULL,
    total_price  NUMERIC(10,2) NOT NULL
);

-- Outbox Pattern: eventos gravados junto com a transação do pedido
CREATE TABLE outbox_messages (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    type            VARCHAR(200) NOT NULL,      -- ex: "OrderCreatedEvent"
    payload         JSONB NOT NULL,
    status          VARCHAR(20) NOT NULL DEFAULT 'pending',  -- pending | sent | failed
    idempotency_key VARCHAR(100) UNIQUE,        -- evita reprocessamento duplicado
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    processed_at    TIMESTAMPTZ
);

CREATE TABLE audit_logs (
    id         UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    entity     VARCHAR(100) NOT NULL,
    entity_id  UUID NOT NULL,
    action     VARCHAR(50) NOT NULL,            -- Created | Updated | Deleted
    changed_by VARCHAR(100),
    changed_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    snapshot   JSONB
);

-- Índices para performance
CREATE INDEX idx_orders_customer_id   ON orders(customer_id);
CREATE INDEX idx_orders_status        ON orders(status);
CREATE INDEX idx_orders_created_at    ON orders(created_at);
CREATE INDEX idx_order_items_order_id ON order_items(order_id);
CREATE INDEX idx_order_items_product_id ON order_items(product_id);
CREATE INDEX idx_audit_entity_id      ON audit_logs(entity_id);
CREATE INDEX idx_outbox_status        ON outbox_messages(status) WHERE status = 'pending';
```

---

## Endpoints

### Auth
| Método | Rota | Descrição |
|--------|------|-----------|
| POST | /api/auth/login | Autentica usuário, retorna JWT + refresh token |
| POST | /api/auth/refresh | Rotaciona refresh token e emite novo JWT |

### Customers
| Método | Rota | Descrição |
|--------|------|-----------|
| POST | /api/customers | Cadastrar cliente |
| GET | /api/customers/{id} | Buscar cliente por id |
| GET | /api/customers?cursor=&limit= | Listar clientes (cursor-based) |
| PUT | /api/customers/{id} | Atualizar cliente |

### Orders
| Método | Rota | Descrição |
|--------|------|-----------|
| POST | /api/orders | Criar pedido |
| GET | /api/orders/{id} | Buscar pedido por id |
| GET | /api/orders?cursor=&limit=&status=&customerId= | Listar pedidos (cursor-based, filtros) |
| PUT | /api/orders/{id}/pay | Pagar pedido |
| PUT | /api/orders/{id}/cancel | Cancelar pedido |
| GET | /api/orders/{id}/items | Itens do pedido |

### Products
| Método | Rota | Descrição |
|--------|------|-----------|
| POST | /api/products | Cadastrar produto |
| GET | /api/products?cursor=&limit= | Listar produtos (cursor-based) |
| PUT | /api/products/{id}/stock | Atualizar estoque |

### Audit
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /api/audit/{entityId} | Histórico de mudanças (yield stream) |

### Health
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /health | Health check geral |
| GET | /health/db | Health check do PostgreSQL |
| GET | /metrics | Métricas OpenTelemetry |

---

## Paginação: Cursor-Based

Todos os endpoints de listagem usam cursor-based pagination. O cursor é o `created_at` (ou `id`) do último item retornado, codificado em base64.

```csharp
// Exemplo de query cursor-based no ListOrdersHandler
public record ListOrdersQuery(
    string? Cursor,      // base64(created_at + id do último item)
    int Limit = 20,
    string? Status = null,
    Guid? CustomerId = null
) : IRequest<PagedResult<OrderDto>>;

// No handler, a query fica assim:
query = query
    .Where(o => o.CreatedAt < cursorDate || (o.CreatedAt == cursorDate && o.Id < cursorId))
    .OrderByDescending(o => o.CreatedAt)
    .ThenByDescending(o => o.Id)
    .Take(Limit + 1); // +1 para saber se há próxima página
```

Vantagens sobre offset: sem drift em dados mutáveis, performance constante em grandes volumes.

---

## Outbox Pattern

O `PayOrderHandler` não publica eventos diretamente. Ele grava o evento na tabela `outbox_messages` **dentro da mesma transação** do pedido. Um `BackgroundService` (`OutboxWorker`) lê as mensagens pendentes e as publica, marcando como `sent`.

```csharp
// PayOrderHandler.cs — transação atômica
await using var transaction = await _db.Database.BeginTransactionAsync(ct);

order.MarkAsPaid();
_db.Orders.Update(order);

_db.OutboxMessages.Add(new OutboxMessage
{
    Type = nameof(OrderPaidEvent),
    Payload = JsonSerializer.Serialize(new OrderPaidEvent(order.Id)),
    IdempotencyKey = $"pay-{order.Id}"
});

await _db.SaveChangesAsync(ct);
await transaction.CommitAsync(ct);
```

```csharp
// OutboxWorker.cs — BackgroundService
protected override async Task ExecuteAsync(CancellationToken ct)
{
    while (!ct.IsCancellationRequested)
    {
        var messages = await _outboxRepo.GetPendingAsync(batchSize: 20, ct);
        foreach (var msg in messages)
        {
            await _publisher.PublishAsync(msg, ct);
            await _outboxRepo.MarkAsSentAsync(msg.Id, ct);
        }
        await Task.Delay(TimeSpan.FromSeconds(5), ct);
    }
}
```

---

## Audit Log via Interceptor

O `AuditInterceptor` herda de `SaveChangesInterceptor` e detecta automaticamente entidades modificadas, sem necessidade de chamada manual nos handlers.

```csharp
public class AuditInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct)
    {
        var context = eventData.Context!;
        var entries = context.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted);

        foreach (var entry in entries)
        {
            context.Set<AuditLog>().Add(new AuditLog
            {
                Entity    = entry.Entity.GetType().Name,
                EntityId  = (Guid)entry.Property("Id").CurrentValue!,
                Action    = entry.State.ToString(),
                ChangedAt = DateTime.UtcNow,
                Snapshot  = JsonSerializer.Serialize(entry.CurrentValues.ToObject())
            });
        }

        return await base.SavingChangesAsync(eventData, result, ct);
    }
}
```

Registrado no `AppDbContext`:
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder options)
    => options.AddInterceptors(new AuditInterceptor());
```

---

## Autenticação JWT (implementação real)

### Geração do token

```csharp
// JwtTokenGenerator.cs
public string GenerateToken(User user)
{
    var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var claims = new[]
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

    var token = new JwtSecurityToken(
        issuer:   _config["Jwt:Issuer"],
        audience: _config["Jwt:Audience"],
        claims:   claims,
        expires:  DateTime.UtcNow.AddMinutes(15),
        signingCredentials: creds
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
}
```

### Refresh token com rotação

```csharp
// RefreshTokenHandler.cs
var user = await _userRepo.GetByRefreshTokenAsync(command.RefreshToken, ct);

if (user is null || user.RefreshTokenExpiresAt < DateTime.UtcNow)
    throw new UnauthorizedException("Refresh token inválido ou expirado.");

// rotaciona: invalida o token anterior e emite um novo
user.RefreshToken = Guid.NewGuid().ToString();
user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);

await _userRepo.UpdateAsync(user, ct);

return new TokenResponse(
    AccessToken:  _jwtGenerator.GenerateToken(user),
    RefreshToken: user.RefreshToken
);
```

### Configuração no Program.cs

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
        };
    });

app.UseAuthentication();
app.UseAuthorization();
```

Controllers protegidos com `[Authorize]` e roles:
```csharp
[Authorize(Roles = "admin")]
[HttpPut("{id}/stock")]
public async Task<IActionResult> UpdateStock(...) { ... }
```

---

## Resiliência com Polly

```csharp
// StockService — retry com backoff exponencial
services.AddHttpClient<IStockService, StockService>()
    .AddPolicyHandler(HttpPolicyExtensions
        .HandleTransientHttpError()
        .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))));

// PaymentService — circuit breaker + idempotency key no header
services.AddHttpClient<IPaymentService, PaymentService>()
    .AddPolicyHandler(HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(
            handledEventsAllowedBeforeBreaking: 5,
            durationOfBreak: TimeSpan.FromSeconds(30)));
```

O `PaymentService` injeta o `Idempotency-Key` no header de cada requisição:
```csharp
request.Headers.Add("Idempotency-Key", idempotencyKey);
```

---

## CancellationToken — propagação correta

O token deve vir do `HttpContext` e ser propagado até os serviços externos, passando por todos os handlers e repositórios.

```csharp
// Controller
[HttpPost]
public async Task<IActionResult> CreateOrder(
    CreateOrderCommand command,
    CancellationToken ct)           // ← vem do ASP.NET Core automaticamente
    => Ok(await _mediator.Send(command, ct));

// Handler
public async Task<Guid> Handle(CreateOrderCommand command, CancellationToken ct)
{
    var customer = await _customerRepo.GetByIdAsync(command.CustomerId, ct);
    await _stockService.ReserveAsync(command.Items, ct);   // ← propagado ao HTTP client
    await _db.SaveChangesAsync(ct);
}
```

---

## Docker Compose

```yaml
# docker-compose.yml
services:
  postgres:
    image: postgres:16
    environment:
      POSTGRES_DB: order_management
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data

  jaeger:
    image: jaegertracing/all-in-one:latest
    ports:
      - "16686:16686"   # UI
      - "4317:4317"     # OTLP gRPC
      - "4318:4318"     # OTLP HTTP

  wiremock:
    image: wiremock/wiremock:latest
    ports:
      - "8089:8080"
    volumes:
      - ./wiremock:/home/wiremock

volumes:
  pgdata:
```

---

## Pacotes NuGet

```
# ORM e Banco
Microsoft.EntityFrameworkCore
Npgsql.EntityFrameworkCore.PostgreSQL
Microsoft.EntityFrameworkCore.Design

# CQRS
MediatR
MediatR.Extensions.Microsoft.DependencyInjection

# Validação
FluentValidation
FluentValidation.DependencyInjectionExtensions

# Resiliência
Polly
Microsoft.Extensions.Http.Polly

# Observabilidade
OpenTelemetry
OpenTelemetry.Extensions.Hosting
OpenTelemetry.Instrumentation.AspNetCore
OpenTelemetry.Instrumentation.Http
OpenTelemetry.Exporter.Console
OpenTelemetry.Exporter.Jaeger

# Autenticação
Microsoft.AspNetCore.Authentication.JwtBearer
System.IdentityModel.Tokens.Jwt

# Testes
xunit
FluentAssertions
Moq
Microsoft.AspNetCore.Mvc.Testing
NetArchTest.Rules
Testcontainers.PostgreSql
WireMock.Net                                  ← mock de HTTP externo nos IntegrationTests
```

---

## Onde cada conceito é aplicado

| Conceito | Onde no projeto | Motivação concreta |
|----------|-----------------|-------------------|
| Testes | UnitTests (Domain), IntegrationTests (API+DB+WireMock), ArchTests | Pirâmide de testes completa |
| DIP / DI | Interfaces no Domain, implementações na Infrastructure | Inversão de dependência real |
| Static vs Interface | PaymentService usa interface, nunca static | Permite mock nos testes |
| SOLID | Order aggregate (SRP), IRepository (ISP), handlers (OCP) | Coesão e extensibilidade |
| Clean Architecture | Estrutura de pastas por camada | Dependências sempre para dentro |
| Config de banco | AppDbContext, connection string, appsettings por ambiente | Separação dev/staging/prod |
| IQueryable | ListOrdersHandler com cursor-based pagination e filtros dinâmicos | Consultas compostas sem carregar tudo |
| Migrate | `dotnet ef migrations add` + migrate no startup | Versionamento do schema |
| Pacotes | Polly, MediatR, OpenTelemetry, FluentValidation, EF Core | Ecossistema real de produção |
| CQRS | Commands e Queries separados via MediatR | Leitura e escrita com responsabilidades distintas |
| CancellationToken | Todos os handlers, repositórios e HttpClients | Propagação real desde o HttpContext |
| Hexagonal vs Clean | Comparar as duas arquiteturas nos trade-offs | Decisão arquitetural documentada |
| Classe vs Record | Commands/Queries como `record`, Entities como `class` | Imutabilidade onde faz sentido |
| Yield Return | `GetAuditLogsHandler` — stream linha a linha sem carregar tudo na memória | Volume potencialmente alto de registros |
| Span\<T\> | `CursorSerializer` — encode/decode do cursor em base64 sem alocação | Justificativa real: hot path de listagem |
| ArrayPool\<T\> | `OutboxWorker` — buffer reutilizável para o batch de mensagens | Reduz pressão no GC em loop contínuo |
| Middleware | Exception, CorrelationId, Logging de request | Pipeline do ASP.NET Core |
| Polly | Retry no StockService, Circuit Breaker + idempotency key no PaymentService | Resiliência e idempotência |
| MediatR | Commands/Queries + pipeline behaviors | Desacoplamento entre camadas |
| OpenTelemetry | Traces por request, métricas, logs estruturados → Jaeger | Observabilidade end-to-end |
| Outbox Pattern | `outbox_messages` + `OutboxWorker` | Consistência eventual confiável |
| Audit Interceptor | `AuditInterceptor : SaveChangesInterceptor` | Audit automático sem poluir handlers |
| JWT real | `JwtTokenGenerator` + refresh token com rotação | Autenticação stateless completa |
| Cursor Pagination | `ListOrdersHandler`, `ListCustomersHandler`, `ListProductsHandler` | Performance e estabilidade em grandes volumes |
| WireMock.Net | IntegrationTests de PaymentService e StockService | Testes de integração sem dependência real |

---

## Ordem de Construção

### Semana 1A — Domain puro
- [ ] Entities: Order, OrderItem, Customer, Product, User
- [ ] ValueObjects: Money, Address, OrderStatus
- [ ] Domain Events: OrderCreatedEvent, OrderPaidEvent, OrderCancelledEvent
- [ ] Interfaces de repositório: IOrderRepository, ICustomerRepository, IProductRepository, IOutboxRepository
- [ ] Exceptions de domínio
- [ ] **Testes unitários do Domain** (sem I/O — roda instantâneo)

### Semana 1B — Infrastructure + banco rodando
- [ ] Docker Compose: PostgreSQL + Jaeger + WireMock
- [ ] AppDbContext + configurações de entidade
- [ ] `AuditInterceptor` (SaveChangesInterceptor)
- [ ] Migrations + seed de dados
- [ ] Repositórios: Order, Customer, Product, Outbox
- [ ] `JwtTokenGenerator` + `RefreshTokenStore`

### Semana 2 — Aplicação e Validação
- [ ] MediatR: Commands, Queries, Handlers para Orders, Customers, Products e Auth
- [ ] Cursor-based pagination nos handlers de listagem
- [ ] FluentValidation: validadores por command
- [ ] Pipeline Behaviors: Logging, Validation e Tracing
- [ ] Controllers + endpoints de Auth

### Semana 3 — Resiliência, Observabilidade e Testes
- [ ] Polly: retry no StockService, circuit breaker + idempotency key no PaymentService
- [ ] CancellationToken propagado corretamente em todos os handlers e HttpClients
- [ ] Outbox Pattern: `OutboxWorker` (BackgroundService)
- [ ] OpenTelemetry: traces, métricas, logs estruturados → Jaeger
- [ ] `Span<T>` no CursorSerializer, `ArrayPool` no OutboxWorker
- [ ] Testes de integração com Testcontainers + WireMock.Net
- [ ] ArchTests: garantir que camadas não se cruzam
