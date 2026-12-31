# Cenários de teste

## Domínio

| Cenário | Resultado esperado |
| --- | --- |
| CPF com dígitos verificadores corretos | documento aceito |
| CPF com todos os dígitos iguais | `DomainException` |
| Débito menor ou igual ao saldo | saldo atualizado |
| Débito maior que o saldo | `DomainException` |
| Telefone com DDD e máscara | chave `+55` normalizada |
| EVP que não é GUID | `DomainException` |

## Aplicação

| Cenário | Resultado esperado |
| --- | --- |
| Transferência válida | origem debita, destino credita, duas partidas, um evento |
| Segunda chamada com a mesma chave de idempotência | mesma transferência, saldo inalterado |
| Destino igual à origem | `DomainException` |
| Conta inexistente | `DomainException` |
| Chave PIX duplicada | `DomainException` |
