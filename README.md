# Livro-Razão PIX

API de iniciação PIX com **livro-razão de partidas dobradas**, pensada para demonstrar desenho de sistemas financeiros em C# / .NET 11.

O serviço abre contas, registra chaves PIX, transfere valores com **idempotência** e grava o débito e o crédito correspondentes. Cada transferência concluída gera um evento na **caixa de saída**, pronto para publicação posterior.

## Por que este projeto existe

Em entrevistas para vagas sênior de bancos e fintechs, o que costuma ser avaliado é:

- invariantes de domínio (saldo, CPF, chave PIX);
- consistência da transferência;
- reprocessamento seguro via `Idempotency-Key`;
- separação entre regra de negócio e infraestrutura.

## Arquitetura

Arquitetura limpa com portas e adaptadores:

```
src/
  PixLedger.Domain          entidades, objetos de valor, fábrica de chaves PIX
  PixLedger.Application     casos de uso, validação e contratos
  PixLedger.Infrastructure  EF Core, repositórios, relógio
  PixLedger.Api             HTTP, OpenAPI e Scalar
tests/
  PixLedger.UnitTests       cenários de domínio e aplicação
```

Os endpoints HTTP ficam em `src/PixLedger.Api/Program.cs`. A regra de negócio fica nos serviços da camada de aplicação.

### Princípios SOLID

- **S**: cada normalizador trata um único tipo de chave PIX.
- **O**: novos tipos de chave entram pela fábrica, sem alterar o caso de uso.
- **L**: repositórios em memória dos testes substituem os de EF Core.
- **I**: portas pequenas (`IAccountRepository`, `IOutboxStore`, `IClock`).
- **D**: aplicação depende de abstrações, não de PostgreSQL.

### Padrões de projeto

| Padrão | Onde aparece |
| --- | --- |
| Fábrica | `PixKeyNormalizerFactory` |
| Estratégia | `IPixKeyNormalizer` e implementações por tipo de chave |
| Repositório | persistência de conta, chave, transferência e razão |
| Unidade de trabalho | `PixLedgerDbContext` |
| Caixa de saída | `OutboxMessage` gravado na mesma transação da transferência |

## Como rodar

Pré-requisitos: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```powershell
dotnet restore PixLedger.slnx
dotnet test PixLedger.slnx
dotnet run --project src/PixLedger.Api
```

A API sobe em `http://localhost:5131` com banco em memória. Documentação interativa:

- Scalar: `http://localhost:5131/scalar`
- OpenAPI: `http://localhost:5131/openapi/v1.json`

### PostgreSQL (opcional)

```powershell
docker compose up -d
$env:ConnectionStrings__PixLedger = "Host=localhost;Port=5432;Database=pixledger;Username=pix;Password=pix"
dotnet run --project src/PixLedger.Api
```

## Exemplos com curl

Os comandos abaixo assumem a API em `http://localhost:5131`. Troque `CONTA_ORIGEM`, `CONTA_DESTINO` e `TRANSFERENCIA_ID` pelos identificadores devolvidos nas respostas.

Verificar disponibilidade:

```bash
curl -s http://localhost:5131/health
```

Abrir conta de origem:

```bash
curl -s -X POST http://localhost:5131/accounts ^
  -H "Content-Type: application/json" ^
  -d "{\"holderName\":\"Maria Silva\",\"document\":\"52998224725\",\"initialBalance\":200}"
```

Abrir conta de destino:

```bash
curl -s -X POST http://localhost:5131/accounts ^
  -H "Content-Type: application/json" ^
  -d "{\"holderName\":\"Joao Souza\",\"document\":\"39053344705\",\"initialBalance\":10}"
```

Consultar conta:

```bash
curl -s http://localhost:5131/accounts/CONTA_ORIGEM
```

Registrar chave PIX de e-mail na conta de destino:

```bash
curl -s -X POST http://localhost:5131/accounts/CONTA_DESTINO/pix-keys ^
  -H "Content-Type: application/json" ^
  -d "{\"type\":2,\"value\":\"joao@banco.com\"}"
```

Tipos de chave: `1` CPF, `2` e-mail, `3` telefone, `4` EVP.

Listar chaves da conta:

```bash
curl -s http://localhost:5131/accounts/CONTA_DESTINO/pix-keys
```

Transferir R$ 50,00:

```bash
curl -s -X POST http://localhost:5131/pix/transfers ^
  -H "Content-Type: application/json" ^
  -H "Idempotency-Key: 7c9e6679-7425-40de-944b-e07fc1f90ae7" ^
  -d "{\"sourceAccountId\":\"CONTA_ORIGEM\",\"destinationKey\":\"joao@banco.com\",\"amount\":50}"
```

Repetir a mesma `Idempotency-Key` devolve a transferência original, sem novo débito:

```bash
curl -s -X POST http://localhost:5131/pix/transfers ^
  -H "Content-Type: application/json" ^
  -H "Idempotency-Key: 7c9e6679-7425-40de-944b-e07fc1f90ae7" ^
  -d "{\"sourceAccountId\":\"CONTA_ORIGEM\",\"destinationKey\":\"joao@banco.com\",\"amount\":50}"
```

Consultar transferência e razão da conta:

```bash
curl -s http://localhost:5131/pix/transfers/TRANSFERENCIA_ID
curl -s http://localhost:5131/accounts/CONTA_ORIGEM/ledger
curl -s http://localhost:5131/accounts/CONTA_DESTINO
```

No PowerShell, o `^` pode ser trocado por crase `` ` ``. No Git Bash ou WSL, use `\` no fim da linha.

## Testes

```powershell
dotnet test PixLedger.slnx
```

Cenários cobertos:

- CPF válido e inválido
- débito com saldo suficiente e insuficiente
- normalização de telefone, e-mail e EVP
- transferência com partidas dobradas e evento na caixa de saída
- idempotência da mesma chave
- rejeição de transferência para a própria conta

Os cenários detalhados estão em [docs/cenarios-de-teste.md](docs/cenarios-de-teste.md).

## Decisões

- Valores usam `decimal` com duas casas, em reais.
- Lançamentos são imutáveis; o saldo da conta é a posição atual.
- Sem Docker, o EF Core em memória permite avaliar o fluxo completo.
- Com PostgreSQL, o mesmo modelo é persistido de forma relacional.
