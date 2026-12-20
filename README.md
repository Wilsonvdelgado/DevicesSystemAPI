# DevicesSystem API

API REST para cadastro e gerenciamento de devices, construída com ASP.NET Core e SQL Server.

## Tecnologias

- .NET 10
- Entity Framework Core
- SQL Server 2022
- Docker Compose

## Executar com Docker Compose

Requisitos: Docker Desktop com Docker Compose.

1. Configure a variável `DB_PASSWORD` no arquivo `.env` na raiz do projeto.
2. Na raiz do projeto, execute:

   ```bash
   docker compose up --build
   ```

3. A API fica disponível em `http://localhost:8080`.
4. Para encerrar, execute `docker compose down`.

O SQL Server publica a porta `1433` e persiste os dados no volume Docker `devices_sql_data`.

## Executar a API localmente

Requisitos: .NET 10 SDK e uma instância do SQL Server acessível.

Configure a connection string `ConnectionStrings:connection` para o seu ambiente, preferencialmente com User Secrets ou variável de ambiente (`ConnectionStrings__connection`), sem incluir senhas no controle de versão. Em seguida, a partir da raiz:

A configuração de desenvolvimento disponibiliza a documentação OpenAPI em `/openapi/v1.json` e a interface Scalar em `/scalar`.

## Endpoints

A rota base é `/Devices`.

| Método   | Rota            | Descrição                                                  |
| -------- | --------------- | ---------------------------------------------------------- |
| `POST`   | `/Devices`      | Cadastra um device.                                        |
| `GET`    | `/Devices`      | Lista devices; aceita filtros opcionais `brand` e `state`. |
| `GET`    | `/Devices/{id}` | Busca um device pelo ID.                                   |
| `PATCH`  | `/Devices/{id}` | Atualiza parcialmente um device.                           |
| `DELETE` | `/Devices/{id}` | Exclui um device, exceto quando estiver em uso.            |

A solução é organizada em camadas. A API depende das camadas de Aplicação e Infraestrutura para expor os endpoints e acessar os dados. A Aplicação contém os serviços e depende do Domínio e do projeto de Exceções. A Infraestrutura implementa o acesso ao SQL Server e depende do Domínio. O Domínio concentra as entidades e regras de negócio, mantendo as dependências externas ao mínimo.
O fluxo principal é: API → Aplicação → Domínio, enquanto a Infraestrutura fornece à Aplicação as implementações de persistência por meio de injeção de dependência.
