# 🏋️ Pagnan Fit Training

Aplicativo mobile desenvolvido com **.NET MAUI** para auxiliar praticantes de musculação no gerenciamento de treinos, acompanhamento de evolução e execução de fichas de treinamento.

O projeto foi construído utilizando arquitetura em camadas, seguindo os princípios de separação de responsabilidades, MVVM e persistência local de dados.

---

## 📱 Funcionalidades

### Treinos Prontos

* Modelos de treino pré-configurados
* Treinos masculinos
* Treinos femininos
* Treinos para idosos
* Diferentes níveis de experiência

### Treinos Personalizados

* Criação de fichas personalizadas
* Seleção de exercícios
* Organização por sessões
* Gerenciamento completo do treino

### Execução de Treino

* Registro de séries
* Registro de cargas
* Controle de progresso
* Cronômetro de descanso
* Histórico de execução

### Evolução e Progressão

* Acompanhamento de cargas
* Histórico de exercícios
* Visualização de progressão
* Controle de desempenho ao longo do tempo

### Relatórios

* Exportação de informações
* Geração de documentos utilizando QuestPDF

---

## 🏗️ Arquitetura

O projeto segue uma estrutura em camadas:

```text
PagnanFitTraining
│
├── PagnanFitTraining.Maui
│   ├── Views
│   ├── ViewModels
│   └── Recursos da aplicação
│
├── PagnanFitTraining.Core
│   ├── Models
│   ├── Interfaces
│   ├── Services
│   └── Utils
│
└── PagnanFitTraining.Data
    ├── Repositories
    ├── Seed
    └── DbContext
```

### Responsabilidades

#### Core

Contém toda a regra de negócio da aplicação:

* Modelos de domínio
* Interfaces de repositório
* Serviços
* Utilitários

#### Data

Responsável pelo acesso aos dados:

* Entity Framework Core
* SQLite
* Repositórios
* Seed inicial de exercícios e modelos de treino

#### Maui

Camada de apresentação:

* Páginas
* Navegação
* ViewModels
* Componentes visuais

---

## 🛠️ Tecnologias Utilizadas

* .NET 10
* .NET MAUI
* C#
* XAML
* Entity Framework Core
* SQLite
* CommunityToolkit.MVVM
* CommunityToolkit.Maui
* QuestPDF

---

## 📂 Principais Recursos

### Exercícios

Cadastro e gerenciamento de exercícios para diferentes grupos musculares.

### Modelos de Treino

Biblioteca de treinos pré-configurados para diversos objetivos.

### Histórico

Registro de sessões realizadas pelo usuário.

### Progressão

Acompanhamento da evolução das cargas utilizadas.

### Cronômetro

Controle de intervalos entre séries.

---

## 🚀 Como Executar

### Pré-requisitos

* Visual Studio 2026 ou superior
* .NET 10 SDK
* Workload .NET MAUI instalada

### Clonar o Projeto

```bash
git clone https://github.com/SEU-USUARIO/PagnanFitTraining.git
```

### Restaurar Dependências

```bash
dotnet restore
```

### Executar

```bash
dotnet build
```

Ou abra a solução no Visual Studio e execute em:

* Android
* Windows
* iOS
* MacCatalyst

---

## 🗄️ Banco de Dados

O aplicativo utiliza SQLite para armazenamento local.

O banco é inicializado automaticamente através do processo de Seed, carregando:

* Exercícios
* Categorias
* Modelos de treino
* Estruturas iniciais da aplicação

---

## 📈 Roadmap

* [ ] Sincronização em nuvem
* [ ] Compartilhamento de treinos
* [ ] Dashboard de evolução
* [ ] Backup automático
* [ ] Integração com smartwatches
* [ ] Sistema de assinaturas

---

## 👨‍💻 Autor

**Felipe Pagnan**

Software Engineer especializado em desenvolvimento .NET, arquitetura de software e aplicações multiplataforma.

LinkedIn:
https://www.linkedin.com/in/felipe-pagnan/

---

## 📄 Licença

Este projeto está sob a licença Pagnan.

Sinta-se à vontade para estudar, utilizar e contribuir com melhorias.
