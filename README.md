# Pix Ledger

API de iniciação PIX com **livro-razão de partidas dobradas**, pensada para demonstrar desenho de sistemas financeiros em C# / .NET 11.

O serviço abre contas, registra chaves PIX, transfere valores com **idempotência** e grava o débito e o crédito correspondentes. Cada transferência concluída gera um evento no **outbox**, pronto para publicação posterior.

## Por que este projeto existe

Em entrevistas para vagas sênior de bancos e fintechs, o que costuma ser avaliado é:

- invariantes de domínio (saldo, CPF, chave PIX);
- consistência da transferência;
- reprocessamento seguro via `Idempotency-Key`;
- separação entre regra de negócio e infraestrutura.

## Arquitetura

Clean Architecture com portas e adaptadores:

```
src/
  PixLedger.Domain          entidades, value objects, fábrica de chaves PIX
  PixLedger.Application     casos de uso, validação e contratos
  PixLedger.Infrastructure  EF Core, repositórios, relógio
  PixLedger.Api             HTTP, OpenAPI e Scalar
tests/
  PixLedger.UnitTests       cenários de domínio e aplicação
```

### Princípios SOLID

- **S**: cada normalizador trata um único tipo de chave PIX.
- **O**: novos tipos de chave entram pela fábrica, sem alterar o caso de uso.
- **L**: repositórios em memória dos testes substituem os de EF Core.
- **I**: portas pequenas (`IAccountRepository`, `IOutboxStore`, `IClock`).
- **D**: aplicação depende de abstrações, não de PostgreSQL.

### Padrões de projeto

| Padrão | Onde aparece |
| --- | --- |
| Factory | `PixKeyNormalizerFactory` |
| Strategy | `IPixKeyNormalizer` e implementações por tipo de chave |
| Repository | persistência de conta, chave, transferência e razão |
| Unit of Work | `PixLedgerDbContext` |
| Outbox | `OutboxMessage` gravado na mesma transação da transferência |

## Como rodar

Pré-requisitos: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```powershell
dotnet restore PixLedger.slnx
dotnet test PixLedger.slnx
dotnet run --project src/PixLedger.Api
```

A API sobe com banco em memória. Documentação interativa:

- Scalar: `http://localhost:5xxx/scalar`
- OpenAPI: `http://localhost:5xxx/openapi/v1.json`

A porta aparece no log do `dotnet run`.

### PostgreSQL (opcional)

```powershell
docker compose up -d
$env:ConnectionStrings__PixLedger = "Host=localhost;Port=5432;Database=pixledger;Username=pix;Password=pix"
dotnet run --project src/PixLedger.Api
```

## Exemplos HTTP

Abrir conta:

```http
POST /accounts
Content-Type: application/json

{
  "holderName": "Maria Silva",
  "document": "529.982.247-25",
  "initialBalance": 200
}
```

Registrar chave:

```http
POST /accounts/{id}/pix-keys
Content-Type: application/json

{
  "type": 2,
  "value": "maria@banco.com"
}
```

Tipos: `1` CPF, `2` e-mail, `3` telefone, `4` EVP.

Transferir:

```http
POST /pix/transfers
Idempotency-Key: 7c9e6679-7425-40de-944b-e07fc1f90ae7
Content-Type: application/json

{
  "sourceAccountId": "...",
  "destinationKey": "maria@banco.com",
  "amount": 50
}
```

Repetir a mesma `Idempotency-Key` devolve a transferência original, sem novo débito.

## Testes

```powershell
dotnet test PixLedger.slnx
```

Cenários cobertos:

- CPF válido e inválido
- débito com saldo suficiente e insuficiente
- normalização de telefone, e-mail e EVP
- transferência com partidas dobradas e evento de outbox
- idempotência da mesma chave
- rejeição de transferência para a própria conta

## Decisões

- Valores usam `decimal` com duas casas, em reais.
- Lançamentos são imutáveis; o saldo da conta é a posição atual.
- Sem Docker, o EF Core InMemory permite avaliar o fluxo completo.
- Com PostgreSQL, o mesmo modelo é persistido de forma relacional.
