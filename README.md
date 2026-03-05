# AlunosAPI

API REST para gerenciamento de alunos desenvolvida com ASP.NET Core seguindo o padrão **Arquitetura Hexagonal (Ports and Adapters)**.

---

## 📚 Conceitos Aprendidos

- Arquitetura Hexagonal (Ports and Adapters)
- Separação em camadas (Domain, Application, Infrastructure, API)
- Interfaces como contratos (Ports)
- Injeção de Dependência
- CRUD completo com API REST
- Regras de negócio na camada Service
- Documentação automática com Swagger

---

## 🗂️ Estrutura do Projeto

```
AlunosAPI/
├── Controllers/
│   └── AlunoController.cs          # Adaptador de entrada
├── Domain/
│   ├── Entities/
│   │   ├── BaseEntity.cs           # Id e CreatedAt automáticos
│   │   └── Aluno.cs                # Entidade principal
│   └── Interfaces/
│       ├── IServices/
│       │   └── IAlunoService.cs    # Porta de entrada
│       └── IRepositories/
│           └── IAlunoRepository.cs # Porta de saída
├── Application/
│   ├── DTOs/
│   │   └── CreateAlunoDTO.cs       # Molde dos dados de entrada
│   └── Services/
│       └── AlunoService.cs         # Regras de negócio
├── Infrastructure/
│   └── Repositories/
│       └── AlunoRepository.cs      # Implementação do repositório
└── Program.cs                      # Configuração e injeção de dependência
```

---

## ⚙️ Tecnologias

- [.NET 8.0](https://dotnet.microsoft.com/)
- ASP.NET Core Web API
- C#
- Swagger (OpenAPI)

---

## 🚀 Como Rodar

1. Clone ou abra o projeto no **Visual Studio 2022**
2. Pressione **F5** para rodar
3. O Swagger abrirá automaticamente em `https://localhost:{porta}/swagger`

---

## 🔄 Endpoints

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/Aluno` | Lista todos os alunos |
| POST | `/Aluno` | Matricula um novo aluno |
| PUT | `/Aluno/{id}` | Atualiza os dados de um aluno |
| DELETE | `/Aluno/{id}` | Remove um aluno |

---

## 📋 Exemplo de Requisição POST

```json
{
  "firstName": "João",
  "lastName": "Silva",
  "email": "joao@faculdade.edu"
}
```

---

## 🔒 Regras de Negócio

Implementadas manualmente no `AlunoService.cs`:

- `FirstName` não pode ser nulo ou vazio
- `FirstName` deve ter no máximo 50 caracteres
- `Email` deve terminar com `@faculdade.edu`
- `Email` deve ser único — não pode haver dois alunos com o mesmo email

---

## 🏛️ Arquitetura Hexagonal

O núcleo do sistema (Domain e Application) não conhece tecnologias externas. A comunicação entre camadas é feita sempre através de interfaces.

```
[Controller]          ← Adaptador de Entrada
      ↓ usa
[IAlunoService]       ← Porta de Entrada
      ↓ implementada por
[AlunoService]        ← Núcleo (regras de negócio)
      ↓ usa
[IAlunoRepository]    ← Porta de Saída
      ↓ implementada por
[AlunoRepository]     ← Adaptador de Saída
      ↓
[Lista em Memória]    ← Infraestrutura
```

### Fluxo de chamada:
```
Controller → IAlunoService → AlunoService → IAlunoRepository → AlunoRepository
```

---

## 💉 Injeção de Dependência

Configurada no `Program.cs`:

```csharp
builder.Services.AddScoped<IAlunoService, AlunoService>();
builder.Services.AddScoped<IAlunoRepository, AlunoRepository>();
```

---

## ⚠️ Observações

- Os dados são armazenados **em memória** — ao reiniciar a aplicação os dados são perdidos
- Próximo passo: conectar ao banco de dados com **Entity Framework**
