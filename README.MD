# Compra Programada de Ações — Itaú Corretora

Sistema de investimento recorrente automatizado na carteira Top Five.

---
OBS AS PASTAS DE APPSETTINGS.DEVELOPMENT.JSON
APPSETTINGS.JSON NÃO SUBIRAM PORQUE COLOQUEI NO .GITIGNORE POR POSSUIREM INFORAMÇÕES DO BANCO DE DADOS, LOGO, TERÁ QUE COLOC-LA NA PASTA CompraProgramada.Api

## Stack

| Componente | Tecnologia |
|---|---|
| Backend | .NET 8 / C# |
| Banco | MySQL 8 (via Docker) |
| Mensageria | Apache Kafka (via Docker) |
| ORM | Entity Framework Core 8 (Pomelo MySQL) |
| CQRS | MediatR 12 |
| Testes | xUnit + Moq + FluentAssertions |
| API Docs | Swagger / OpenAPI |

---

## Arquitetura

```
CompraProgramada.Domain          → Entidades, regras de negócio, interfaces
CompraProgramada.Application     → Use cases (Commands/Queries), CQRS, DTOs
CompraProgramada.Infrastructure  → EF Core, Kafka, repositórios, COTAHIST parser
CompraProgramada.API             → Controllers REST, background jobs, middleware
```

**Padrões adotados:** Clean Architecture · DDD · CQRS (MediatR) · Repository Pattern · Unit of Work

---

## Como rodar

### Pré-requisitos
- Docker + Docker Compose
- .NET 8 SDK

### 1. Clonar e configurar

```bash
git clone <repo>
cd CompraProgramada
cp .env.example .env
```

### 2. Subir infraestrutura (MySQL + Kafka)

```bash
docker-compose up -d mysql zookeeper kafka kafka-ui
```

### 3. Rodar a API localmente

```bash
cd src/CompraProgramada.API
dotnet run
```

Acesse: http://localhost:5000/swagger

### 4. Ou subir tudo com Docker

```bash
docker-compose up -d
```

---

## Arquivos COTAHIST

Coloque os arquivos da B3 em `cotacoes/` com o nome `COTAHIST_D{YYYYMMDD}.TXT`:

```
cotacoes/
├── COTAHIST_D20260225.TXT
└── COTAHIST_D20260226.TXT
```

Download: https://www.b3.com.br/pt_br/market-data-e-indices/servicos-de-dados/market-data/historico/mercado-a-vista/cotacoes-historicas/

---

## Rodar os testes

```bash
# Todos os testes
dotnet test

# Com cobertura
dotnet test --collect:"XPlat Code Coverage"

# Relatório de cobertura (requer reportgenerator)
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html
```

---

## Migrations

```bash
cd src/CompraProgramada.Infrastructure

# Criar migration inicial
dotnet ef migrations add InitialCreate \
  --startup-project ../CompraProgramada.API \
  --context AppDbContext

# Aplicar ao banco
dotnet ef database update \
  --startup-project ../CompraProgramada.API
```

---

## Kafka UI

Acesse http://localhost:8090 para monitorar os tópicos:

| Tópico | Conteúdo |
|---|---|
| `ir-dedo-duro` | Eventos de IRRF 0,005% por distribuição |
| `ir-venda` | Eventos de IR 20% sobre lucro em rebalanceamentos |

---

## Endpoints principais

### Cliente
| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/clientes/adesao` | Adesão ao produto |
| POST | `/api/clientes/{id}/saida` | Saída do produto |
| PUT | `/api/clientes/{id}/valor-mensal` | Alterar aporte |
| GET | `/api/clientes/{id}/carteira` | Consultar carteira |
| GET | `/api/clientes/{id}/rentabilidade` | Rentabilidade detalhada |

### Administrativo
| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/admin/cesta` | Cadastrar/alterar cesta Top Five |
| GET | `/api/admin/cesta/atual` | Cesta ativa |
| GET | `/api/admin/cesta/historico` | Histórico de cestas |
| GET | `/api/admin/conta-master/custodia` | Resíduos master |

### Motor
| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/motor/executar-compra` | Execução manual |

---

## Regras de negócio implementadas

- ✅ Divisão do aporte em 3 parcelas (dias 5, 15, 25)
- ✅ Próximo dia útil quando cai em fim de semana
- ✅ Cálculo consolidado com % da cesta Top Five
- ✅ Desconto de resíduos da custódia master
- ✅ Separação lote padrão (×100) + mercado fracionário (ticker+F)
- ✅ Distribuição proporcional ao aporte (truncar)
- ✅ Resíduos mantidos na custódia master
- ✅ Preço médio ponderado (recalculado apenas em compras)
- ✅ IR dedo-duro: 0,005% publicado no Kafka
- ✅ Rebalanceamento por mudança de cesta
- ✅ Rebalanceamento por desvio de proporção (limiar: 5 p.p.)
- ✅ Isenção de IR para vendas ≤ R$ 20.000/mês
- ✅ IR 20% sobre lucro líquido quando vendas > R$ 20.000/mês
- ✅ IR zero quando há prejuízo líquido

---

## Decisões técnicas

**Por que Clean Architecture?** Isola regras de negócio de framework e infraestrutura, facilitando testes unitários sem banco de dados.

**Por que CQRS com MediatR?** O sistema tem fluxos claramente separados: consultas leves (carteira, rentabilidade) e comandos com efeitos colaterais pesados (motor de compra). MediatR também facilita notifications para rebalanceamento assíncrono.

**Por que EF Core com Pomelo MySQL?** Suporte nativo a migrations, mapeamento rico com configurações por `IEntityTypeConfiguration`, e ótima integração com MySQL 8.

**Por que Background Job no próprio processo?** Para simplicidade no desafio. Em produção, usaria Hangfire ou um worker service separado com idempotência garantida pelo campo `COMPRA_JA_EXECUTADA`.

**Preço Médio:** Calculado apenas em compras. Vendas nunca alteram o PM — conforme regra fiscal brasileira.