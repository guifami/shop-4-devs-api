# Shop 4 Devs API

API da loja Shop 4 Devs, de produtos de tecnologia para desenvolvedores: categorias, produtos e usuários, em .NET com SQL Server.

- **Senhas protegidas.** Só o hash é guardado, e ele nunca sai nas respostas.
- **Regras no banco também.** Dois cadastros iguais ao mesmo tempo não passam, porque nome e e-mail são únicos na tabela.
- **Testada de verdade.** 35 testes pela API, com SQL Server real e 100% de cobertura. Abaixo disso o build falha.

O front, em Angular, fica em [shop-4-devs-web](https://github.com/guifami/shop-4-devs-web) e usa um catálogo próprio.

## Arquitetura

Em camadas, com as dependências sempre apontando para o domínio.

```mermaid
flowchart LR
    Cliente([Cliente]) -->|JSON| Web[WebAPI]
    Web --> App[Application] --> Dominio[Domain]
    Infra[Infrastructure] -.->|implementa os repositórios| Dominio
    Web -->|monta tudo| Infra
    Infra -->|Dapper| Banco[(SQL Server)]
```

```mermaid
erDiagram
    TB_CATEGORIAS ||--o{ TB_PRODUTOS : tem
    TB_CATEGORIAS {
        int Id PK
        nvarchar Name
    }
    TB_PRODUTOS {
        uniqueidentifier Id PK
        int CategoryId FK
        nvarchar Name
        nvarchar Description
        decimal Price "zero ou mais"
        int Stock "zero ou mais"
        varbinary Image "opcional"
    }
    TB_USUARIOS {
        uniqueidentifier Id PK
        nvarchar Name UK
        nvarchar Email UK
        varchar Password "hash BCrypt"
    }
```

| Projeto | Conteúdo |
|---|---|
| `Shop4Devs.Domain` | Categoria, produto, usuário e os contratos dos repositórios |
| `Shop4Devs.Application` | Casos de uso e validação dos pedidos |
| `Shop4Devs.Infrastructure` | Consultas com Dapper, criação das tabelas e hash das senhas |
| `Shop4Devs.WebAPI` | Endpoints, erros, CORS e Swagger |
| `Shop4Devs.Tests` | Testes pela API, com o banco de verdade |

## Tecnologias

| Tecnologia | Uso |
|---|---|
| .NET 10 e C# 14 | Base da aplicação |
| ASP.NET Core | Endpoints |
| Dapper | Consultas SQL, sempre com parâmetros |
| SQL Server 2022 | Banco |
| DbUp | Versões do banco |
| FluentValidation | Validação, com mensagens em português |
| BCrypt | Hash das senhas |
| Swagger | Documentação da API |
| xUnit, Testcontainers e Coverlet | Testes com SQL Server real e cobertura |
| Docker Compose | Ambiente completo |
| GitHub Actions | Testes a cada envio |

## Rodar

Precisa apenas do Docker.

```bash
docker compose up --build
```

Abra http://localhost:8080 para testar pelo Swagger. A loja já começa com seis produtos. Para mudar portas ou senha do banco, copie `.env.example` para `.env`.

Para programar com a API fora do Docker, com .NET 10:

```bash
docker compose up database --wait
dotnet run --project src/Shop4Devs.WebAPI
```

Nesse caso ela abre em http://localhost:8081.

## Endpoints

| Método | Caminho | O que faz |
|---|---|---|
| `GET` | `/api/Category` e `/api/Product` | Lista |
| `GET` | `/api/Category/{id}` e `/api/Product/{id}` | Mostra um |
| `POST` | `/api/Category` e `/api/Product` | Cria |
| `PUT` | `/api/Category/{id}` e `/api/Product/{id}` | Muda |
| `DELETE` | `/api/Category/{id}` e `/api/Product/{id}` | Apaga. Uma categoria com produtos não pode ser apagada |
| `POST` | `/api/User` | Cria um usuário |
| `GET` | `/api/User/{id}` ou `/api/User/{nome}` | Mostra um usuário, sem a senha |

```bash
curl localhost:8080/api/User -H 'Content-Type: application/json' \
  -d '{"name":"ana","email":"ana@example.com","password":"uma senha longa"}'
```

Os erros seguem sempre o mesmo formato, o da RFC 9457, com a razão de cada campo:

```json
{ "title": "One or more validation errors occurred.", "status": 400, "errors": { "Name": ["'Name' deve ser informado."] } }
```

## Testes

```bash
dotnet test
```

Precisa do .NET 10 e do Docker ligado, porque os testes sobem um SQL Server.

## Limites conhecidos

A API ainda não tem login: quem a acessa pode mudar produtos e categorias. Por isso o Docker Compose só a abre para a própria máquina.
