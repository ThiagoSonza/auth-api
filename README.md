# Auth.API

Auth.API é uma API de identidade e autenticação para aplicações internas. A solution separa a API HTTP do processamento em background e organiza os casos de uso por domínio.

## Funcionalidades

- **Autenticação**: login com JWT e renovação de tokens.
- **Identidade de usuários**: cadastro, consulta de informações e confirmação de e-mail.
- **Segurança de conta**: recuperação e redefinição de senha, além de autenticação multifator (MFA).
- **Autorização**: políticas baseadas em claims e roles.
- **Gerenciamento de roles**: criação, consulta e exclusão de roles.
- **Mensageria assíncrona**: a API publica eventos no Kafka para processamento pelo Worker. No estado atual, somente `ForgotPasswordConsumer` está explicitamente registrado; confirme o registro dos demais consumidores antes de considerar todos os fluxos ativos.
- **Persistência**: ASP.NET Core Identity e Entity Framework Core com SQL Server.
- **Observabilidade**: logs, métricas e traces instrumentados com OpenTelemetry.

## Arquitetura da solution

| Projeto        | Responsabilidade                                                                      |
| -------------- | ------------------------------------------------------------------------------------- |
| `Api`          | Inicialização da API HTTP, configuração e documentação Swagger.                       |
| `Application`  | Casos de uso, endpoints e infraestrutura de aplicação, incluindo o contexto do banco. |
| `Domain`       | Modelo de domínio.                                                                    |
| `SharedKernel` | Tipos e configurações compartilhados entre projetos.                                  |
| `Worker`       | Consumo de mensagens Kafka e processamento em background, incluindo envio de e-mails. |

Os endpoints são organizados por domínio e mapeados pela API a partir das implementações de `IEndPoint`.

## Versionamento e Swagger

As rotas usam versionamento por segmento de URL, no formato `/api/v{version}`. A versão 1 está marcada como obsoleta e a versão 2 está configurada na API.

Com a API em execução na porta local `5000`, a interface do Swagger fica disponível em:

<http://localhost:5000/swagger>

## Ambiente local

A solution declara `net10.0`; portanto, para compilar os projetos localmente, é necessário o SDK do .NET 10.

O Docker Compose define serviços locais para SQL Server, Kafka, Kafka UI, MailHog e componentes de observabilidade. Para iniciar a stack e construir API e Worker:

```powershell
docker compose up --build
```

Principais portas publicadas pelo Compose:

| Serviço    | Endereço local           |
| ---------- | ------------------------ |
| API        | <http://localhost:5000>  |
| Kafka      | `localhost:9092`         |
| Kafka UI   | <http://localhost:58080> |
| SQL Server | `localhost:1433`         |
| MailHog    | <http://localhost:8025>  |
| Grafana    | <http://localhost:3000>  |
| Prometheus | <http://localhost:9090>  |

### Criar ou atualizar o banco de dados

Com o SQL Server em execução, aplique as migrations existentes para criar ou atualizar o banco:

```powershell
Set-Location .\src\Application
$env:DOTNET_ENVIRONMENT = "Development"

dotnet ef database update `
  --project .\Application.csproj `
  --startup-project ..\Api\Api.csproj `
  --context AppDbContext
```

Execute o comando a partir da raiz do repositório. A factory do `AppDbContext` carrega as configurações de desenvolvimento da API. Para usar outro ambiente, ajuste `DOTNET_ENVIRONMENT`.

## Configuração

As configurações de desenvolvimento ficam nos arquivos `appsettings*.json` da API e do Worker. Elas incluem conexão com o SQL Server, JWT, SMTP, Kafka e o endpoint do OpenTelemetry Collector.

Os nomes `database`, `smtp`, `kafka-identity` e `collector` são endereços usados na rede do Docker Compose. Ao executar a API ou o Worker diretamente no host, configure endereços acessíveis pelo host e ajuste as demais opções de acordo com o ambiente.

Não use segredos de desenvolvimento em ambientes compartilhados ou de produção. Forneça chaves JWT, senhas e credenciais por variáveis de ambiente, secret stores ou mecanismo equivalente, em vez de registrá-las no repositório.
