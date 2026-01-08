# PetsTudo API 🐾

API desenvolvida em .NET 10 para gerenciamento de um e-commerce de produtos para pets. O projeto segue boas práticas de desenvolvimento, princípios SOLID e arquitetura em camadas.

## 🚀 Tecnologias Utilizadas

- **.NET 10** (Web API)
- **Entity Framework Core** (ORM)
- **SQL Server** (Banco de dados)
- **JWT (JSON Web Token)** (Autenticação)
- **BCrypt** (Hashing de senhas)
- **Swagger/OpenAPI** (Documentação da API)

## 🏛️ Arquitetura e Padrões

O projeto foi estruturado visando desacoplamento e testabilidade, utilizando Injeção de Dependência e separação de responsabilidades:

- **Controllers**: Responsáveis apenas por receber requisições e retornar respostas HTTP.
- **Services**: Contêm as regras de negócio (ex: `AuthService`, `ProductService`).
- **Repositories**: Abstraem o acesso a dados (`UserRepository`, `TagRepository`).
- **DTOs (Data Transfer Objects)**: Objetos para transferência de dados entre camadas, garantindo que entidades de domínio não sejam expostas diretamente (ex: `ProdutoCreateRequest`, `UsuarioResponse`).

### Princípios Aplicados
- **SOLID**: Separação clara de responsabilidades com interfaces para autenticação, geração de tokens e acesso a dados, facilitando manutenção e testabilidade.
- **Segurança**: Senhas salvas com hash (BCrypt), uso de JWT para rotas protegidas e sanitização de retornos (não retorna senhas).

## ⚙️ Configuração e Execução

### Pré-requisitos
- .NET SDK 10.0
- SQL Server (LocalDB ou Container)

### Passos
1. **Clone o repositório:**
   ```bash
   git clone https://github.com/seu-usuario/PetsTudo.git
   cd PetsTudo
   ```

2. **Configure a String de Conexão:**
   Edite o arquivo `appsettings.json` e ajuste/crie a `ConnectionStrings:DefaultConnection` para o seu ambiente.

3. **Configure o JWT:**
   No `appsettings.json`, defina suas chaves em `Jwt` (Key, Issuer, Audience).

4. **Execute as Migrations:**
   Crie o banco de dados e as tabelas:
   ```bash
   dotnet ef database update
   ```

5. **Execute a aplicação:**
   ```bash
   dotnet run
   ```
   Acesse em: `https://localhost:7151` ou `http://localhost:5011` (ou a porta configurada).

## 🔌 Endpoints Principais

### Autenticação (`/api/auth`)
- `POST /login`: Autentica um usuário e retorna o Token JWT.
- `POST /register`: Cadastra um novo usuário (retorna dados seguros, sem senha).

### Produtos (Admin) (`/api/produtoadmin`)
- **Requer Autenticação (Role: Admin)**
- `POST /`: Cria um novo produto com tags (ex: `["Ração", "Cães"]`).
- `PUT /{id}`: Atualiza um produto. Suporta atualização parcial e reconciliação de tags.
- `DELETE /{id}`: Remove um produto.

## 📂 Estrutura de Pastas

```
PetsTudo/
├── Controllers/    # Endpoints da API
├── Models/         # Entidades do Domínio (Usuario, Produto, Tag)
├── DTOs/           # Objetos de requisição e resposta
├── Data/           # Contexto do EF Core (AppDbContext)
├── Services/       # Regras de Negócio
├── Repositories/   # Acesso ao Banco de Dados
└── Migrations/     # Histórico de alterações do banco
```
---