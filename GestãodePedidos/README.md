# OrderManagement — Gestão de Pedidos

Web API robusta desenvolvida em **.NET 8** como estudo prático de conceitos arquiteturais e padrões de design corporativos de nível Sênior. 

A solução adota **Clean Architecture**, **CQRS**, resiliência com **Polly**, consistência eventual com **Outbox Pattern**, observabilidade nativa com **OpenTelemetry** (Jaeger) e uma pirâmide de testes automatizados abrangente (Unitários, Arquitetura e Integração com **Testcontainers**).

---

## 🛠️ Tecnologias e Bibliotecas Utilizadas

* **Runtime**: .NET 8.0 SDK
* **Banco de Dados**: PostgreSQL 16 + Entity Framework Core 8
* **Mensageria/CQRS**: MediatR (Commands, Queries & Pipeline Behaviors)
* **Validação**: FluentValidation
* **Resiliência**: Polly (Retry com backoff exponencial & Circuit Breaker)
* **Observabilidade**: OpenTelemetry + Jaeger + Logs Estruturados
* **Testes**:
  * **xUnit**: Executor de testes
  * **FluentAssertions**: Asserções fluídas e legíveis
  * **Testcontainers.PostgreSql**: Inicialização de banco de dados real em contêiner efêmero Docker nos testes de integração
  * **WireMock.Net**: Stubs de APIs HTTP externas (Estoque e Pagamento) nos testes de integração
  * **NetArchTest.Rules**: Asserções de conformidade de design arquitetural

---

## 🏗️ Estrutura Arquitetural (Clean Architecture)

A solução está estruturada em 4 camadas principais sob a pasta `src/`:

1. **OrderManagement.Domain**: O núcleo do sistema. Contém as Entidades (`Order`, `Customer`, `Product`, `User`), Value Objects (`Money`, `Address`, `OrderStatus`), Eventos de Domínio e as interfaces de repositórios. Totalmente isolado de dependências externas.
2. **OrderManagement.Application**: Casos de uso do sistema. Contém os commands, queries, validadores, DTOs e behaviors de pipeline do MediatR (Logging, Validation e Tracing).
3. **OrderManagement.Infrastructure**: Implementação dos detalhes técnicos e I/O. Repositórios EF Core, interceptador de auditoria (`AuditInterceptor`), implementações de segurança (JWT e hash de senhas), Background Service (`OutboxWorker`) e chamadas resilientes com Polly para os serviços externos (`StockService` e `PaymentService`).
4. **OrderManagement.API**: Ponto de entrada ASP.NET Core. Contém os controllers protegidos, middlewares globais (tratamento de exceção e correlação de ID) e configurações de startup.

---

## 🚀 Como Executar o Projeto

### Pré-requisitos
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.
* [Docker Desktop](https://www.docker.com/products/docker-desktop/) ou Docker Engine rodando na máquina.

### Passo 1: Iniciar os Contêineres de Suporte
Na raiz do repositório, execute o comando para iniciar o PostgreSQL, o Jaeger e o WireMock:
```powershell
docker compose up -d
```
Verifique se os contêineres estão rodando com sucesso:
```powershell
docker compose ps
```

### Passo 2: Executar a API
Execute a API utilizando a CLI do .NET:
```powershell
dotnet run --project src/OrderManagement.API
```
* **Nota**: Ao iniciar, a API aplicará automaticamente as migrações pendentes no PostgreSQL e fará o seed do usuário administrador padrão, caso o banco esteja vazio.

---

## 🔐 Autenticação e Credenciais Padrão

A maioria dos endpoints da API exige autenticação JWT. Para testes locais rápidos e validações via Swagger, a aplicação semeia um usuário padrão administrador no banco:

* **E-mail**: `admin@example.com`
* **Senha**: `Password123!`
* **Role**: `admin`

### Como se autenticar no Swagger:
1. Acesse a UI do Swagger em `http://localhost:5067/swagger` (verifique a porta correta nos logs do terminal).
2. Execute a requisição `POST /api/auth/login` informando as credenciais padrão no body.
3. Copie o valor do `accessToken` retornado.
4. Clique no botão **Authorize** no canto superior direito do Swagger.
5. Digite `Bearer ` seguido do token copiado (ex: `Bearer eyJhbGciOi...`) e clique em Authorize.
6. A partir deste momento, os cadeados estarão fechados e todas as rotas protegidas estarão liberadas.

---

## 🔗 Documentação das APIs (Endpoints)

### 1. Autenticação (Auth)
| Método | Rota | Descrição | Requer Auth |
|---|---|---|---|
| **POST** | `/api/auth/login` | Realiza login de usuário, emitindo JWT e Refresh Token. | Não |
| **POST** | `/api/auth/refresh` | Rotaciona o Refresh Token expirado e emite novo JWT. | Não |

### 2. Clientes (Customers)
| Método | Rota | Descrição | Requer Auth |
|---|---|---|---|
| **POST** | `/api/customers` | Cadastra um novo cliente (gera apenas o agregado de Customer). | Não |
| **GET** | `/api/customers/{id}` | Busca os detalhes de um cliente específico pelo ID. | Sim |
| **GET** | `/api/customers` | Lista clientes paginados por cursor Base64 (Query Params: `cursor`, `limit`). | Sim |
| **PUT** | `/api/customers/{id}` | Atualiza os dados de cadastro e endereço de um cliente. | Sim |

### 3. Produtos (Products)
| Método | Rota | Descrição | Requer Auth |
|---|---|---|---|
| **POST** | `/api/products` | Cadastra um novo produto no catálogo. | Sim (Role: `admin`) |
| **GET** | `/api/products` | Lista produtos paginados por cursor Base64 (Query Params: `cursor`, `limit`). | Sim |
| **PUT** | `/api/products/{id}/stock` | Atualiza a quantidade disponível em estoque de um produto. | Sim (Role: `admin`) |

### 4. Pedidos (Orders)
| Método | Rota | Descrição | Requer Auth |
|---|---|---|---|
| **POST** | `/api/orders` | Cria um pedido pendente. Consulta a API de estoque externa do fornecedor (resiliente com **Retry**). | Sim |
| **GET** | `/api/orders/{id}` | Busca os detalhes de um pedido e seus itens associados. | Sim |
| **GET** | `/api/orders` | Lista e filtra pedidos (Query Params: `cursor`, `limit`, `status`, `customerId`). | Sim |
| **PUT** | `/api/orders/{id}/pay` | Processa o pagamento via gateway externo (resiliente com **Circuit Breaker**). Grava evento no Outbox na mesma transação. Exige header `Idempotency-Key`. | Sim |
| **PUT** | `/api/orders/{id}/cancel`| Cancela o pedido (exige justificativa no body). | Sim |

### 5. Auditoria (Audit)
| Método | Rota | Descrição | Requer Auth |
|---|---|---|---|
| **GET** | `/api/audit/{entityId}` | Retorna todo o histórico de alterações (Added, Modified, Deleted) e snapshots JSON de uma entidade. | Sim |

### 6. Diagnóstico e Observabilidade (Health)
| Método | Rota | Descrição | Requer Auth |
|---|---|---|---|
| **GET** | `/health` | Reporta se a API está no ar. | Não |
| **GET** | `/health/db` | Verifica ativamente se a API consegue se conectar ao PostgreSQL. | Não |
| **Visualizador** | `http://localhost:16686` | UI do **Jaeger** para inspecionar os rastros e tempos das requisições. | Não |

---

## 🧪 Como Executar os Testes Automatizados

A suíte de testes pode ser disparada na raiz da solução:
```powershell
dotnet test OrderManagement.sln
```
Isso executará os 14 testes integrados:
1. **Domain/UnitTests** (10 testes): Testes puros de regras de negócio do agregado `Order` (cálculo de descontos, mudanças de status, validações de endereço e dinheiro).
2. **ArchTests** (3 testes): Testes de conformidade arquitetural (garantem que a camada de domínio não referencie dependências externas, que a aplicação não conheça infraestrutura, e que convenções de nomenclatura como o sufixo `Handler` sejam respeitadas).
3. **IntegrationTests** (1 teste complexo): Inicializa um PostgreSQL em Docker via **Testcontainers**, mapeia stubs de rede com **WireMock.Net** e executa um fluxo ponta a ponta (Criar Cliente ➡️ Fazer Login ➡️ Cadastrar Produto ➡️ Criar Pedido ➡️ Pagar Pedido com idempotência ➡️ Dispatch pelo Outbox worker ➡️ Asserção no banco).

---

## 💎 Padrões de Design e Otimizações de Destaque

* **Outbox Pattern Resiliente**: A api de pagamento nunca despacha eventos diretamente. Eles são persistidos como `OutboxMessage` dentro da mesma transação do banco do pedido. O `OutboxWorker` (BackgroundService) os despacha de forma assíncrona garantindo *at-least-once delivery*.
* **Otimização com ArrayPool**: O `OutboxWorker` aluga buffers do `ArrayPool<OutboxMessage>.Shared` para ler e manipular lotes de mensagens sem alocar coleções no Heap em loop contínuo, reduzindo drasticamente a pressão sobre o Garbage Collector (GC).
* **SaveChangesInterceptor**: O `AuditInterceptor` é registrado no pipeline do EF Core. Ele inspeciona a árvore de rastreamento de mudanças, descobre todas as entidades modificadas (inserções, updates e deleções) e cria automaticamente registros históricos na tabela de auditoria com snapshots de seus dados atuais serializados, sem poluir a lógica de aplicação.
* **Hot-Path com Span\<T\>**: A serialização de cursores em Base64 usa `Span<byte>` com `stackalloc` para evitar alocações de strings e arrays temporários no heap de memória rápida.
* **CancellationToken Fim-a-Fim**: Todas as requisições em controllers aceitam o `CancellationToken` emitido pelo ASP.NET Core e o propagam até os repositórios do EF Core e chamadas HTTP externas (`HttpClient`), garantindo que processos sejam abortados imediatamente se o usuário cancelar a requisição.
