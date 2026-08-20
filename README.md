# Clinic API — .NET 8 + PostgreSQL + EF Core + Docker

API REST de referência para uma clínica médica, organizada em camadas e pronta para exploração pelo Swagger.

## Stack
- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 8 + PostgreSQL 16
- JWT Bearer + BCrypt
- Swagger/OpenAPI com Swashbuckle
- Docker Compose
- BackgroundService para disparo de confirmação 24h antes da consulta
- WhatsApp isolado atrás de `IWhatsAppService`; por padrão é um mock que apenas registra o envio no log.

## Arquitetura
`Clinic.Api` → controllers e composição da aplicação  
`Clinic.Application` → contratos/abstrações  
`Clinic.Domain` → entidades, enums e contratos  
`Clinic.Infrastructure` → EF Core, PostgreSQL, JWT, seed e worker de WhatsApp

A separação permite trocar o mock de WhatsApp por Meta WhatsApp Cloud API, Twilio ou outro provedor sem alterar controllers/domínio.

## Rodar com Docker — recomendado
Pré-requisitos: Docker Desktop.

```bash
docker compose up --build
```

Acesse:
- Swagger: http://localhost:8080/swagger
- OpenAPI JSON: http://localhost:8080/swagger/v1/swagger.json
- Health: http://localhost:8080/health

O banco é criado automaticamente e recebe dados de demonstração na primeira inicialização.

## Rodar localmente sem container para a API
Pré-requisitos: .NET 8 SDK e PostgreSQL 16.

1. Suba somente o banco:
```bash
docker compose up -d postgres
```
2. Execute:
```bash
dotnet restore
 dotnet run --project src/Clinic.Api
```
3. Abra o endereço exibido pelo ASP.NET Core e acrescente `/swagger`.

## Usuários de demonstração
| Papel | E-mail | Senha |
|---|---|---|
| Admin | `admin@clinic.local` | `Admin@123` |
| Recepção | `recepcao@clinic.local` | `Recepcao@123` |
| Médico | `ana.silva@clinic.local` | `Doctor@123` |
| Paciente | `joao.paciente@clinic.local` | `Patient@123` |

Use `POST /api/v1/auth/login`, copie `accessToken` e clique em **Authorize** no Swagger usando `Bearer {token}`.

## Dados seed
O seed cria usuários, médico, paciente, cinco consultas e seus registros de confirmação. As consultas são geradas a partir de amanhã para facilitar os testes.

## Fluxo de confirmação via WhatsApp
A cada 15 minutos o worker procura consultas entre 23h e 25h a partir do momento atual, ainda não enviadas e em status `Scheduled`. Ele chama `IWhatsAppService` e marca o envio. No projeto entregue, o serviço é `MockWhatsAppService`, portanto não há envio real.

Para testar manualmente a confirmação/cancelamento:
`POST /api/v1/appointments/{id}/confirmation`

Exemplo:
```json
{ "status": "Confirmed" }
```
ou
```json
{ "status": "Cancelled" }
```

## Boas práticas aplicadas
- Controllers finos e dependências via DI.
- Regras de negócio básicas isoladas das preocupações de infraestrutura.
- `AsNoTracking` nas consultas de leitura.
- Paginação e filtros nos endpoints de listagem.
- Validação de conflitos de agenda.
- Índices e unicidade no banco para e-mail/CRM/documento.
- JWT e roles para autorização.
- `CancellationToken` no worker e chamadas assíncronas.
- `ProblemDetails` habilitado para erros da API.
- Abstração de WhatsApp para substituição por um provedor real.
- Swagger com Bearer authentication, descrições e operações testáveis.

## Segurança para produção
Os usuários e senhas do seed, a chave JWT e credenciais do PostgreSQL são **somente para desenvolvimento**. Em produção use secrets/vault, rotação de chaves, HTTPS, políticas de senha, auditoria, rate limiting e um provedor oficial de WhatsApp.

## Observação sobre Swagger
No .NET 8, Swashbuckle é uma escolha apropriada para gerar Swagger/OpenAPI e Swagger UI. A documentação oficial do ASP.NET Core confirma o uso de Swashbuckle/NSwag para .NET 8 e anteriores.
