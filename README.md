# Sistema de Pesquisa Eleitoral (Arquitetura .NET)

> **Projeto da Disciplina:** Arquitetura .NET [25E4_3]  
> **Instituição:** Instituto Infnet  
> **Aluno:** Wady Jorge

## Visão Geral

Este projeto é uma implementação de referência para a disciplina de Pós-Graduação. O sistema simula uma **Pesquisa Eleitoral Online**, desenhada para suportar alto volume de acessos utilizando estratégias de cache e arquitetura distribuída.

O cenário proposto é de uma startup que precisa entregar uma solução robusta antes das eleições, utilizando uma equipe especialista em tecnologia Microsoft.

## Tecnologias Utilizadas

O projeto foi construído utilizando a stack **.NET 9**:

* **Front-end:** [Blazor WebAssembly](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor) (Client-Side)
    * *Porta:* `5200`
    * *Responsabilidade:* Renderização no navegador do cliente para reduzir carga no servidor.
* **Back-end:** [ASP.NET Core Web API](https://dotnet.microsoft.com/apps/aspnet/apis)
    * *Porta:* `5000`
    * *Responsabilidade:* Regras de negócio, validação e orquestração de dados.
* **Banco de Dados:** PostgreSQL (via Entity Framework Core)
    * *Nota:* Configurado por padrão com **In-Memory Database** para facilitar a correção e testes rápidos sem necessidade de infraestrutura local.
* **Performance:** `IMemoryCache` (Padrão Cache-Aside) para leituras rápidas de resultados.

## Arquitetura

A solução segue o padrão de **Arquitetura em Camadas**:

1.  **Client (Blazor):** Interface rica rodando no navegador do usuário. Comunica-se via HTTP/JSON.
2.  **API (Server):** Camada de serviços que centraliza a segurança e o acesso a dados.
3.  **Shared:** Biblioteca de classes (DTOs) compartilhada, garantindo que Front e Back utilizem os mesmos contratos de dados.

## Como Rodar o Projeto

Pré-requisitos: [.NET SDK 9.0](https://dotnet.microsoft.com/download)

### 1. Clonar o repositório

Abra seu terminal e execute:

```bash
git clone https://github.com/WadyJorge/arquitetura-net-api.git
cd arquitetura-net-api
```

### 2. Rodar a API (Back-end)

A API deve ser iniciada primeiro para servir os dados. Abra um terminal na raiz do projeto e execute:

```bash
cd Api
dotnet run
```

✅ A API estará disponível em: http://localhost:5000

### 3. Rodar o Cliente (Front-end)

Mantenha o terminal da API aberto. Abra um novo terminal na raiz do projeto e execute:

```bash 
cd Client
dotnet run
```

✅ A aplicação abrirá automaticamente no navegador em: http://localhost:5200

## Licença
Este projeto está sob a licença MIT. Sinta-se à vontade para utilizá-lo para fins de estudo.
